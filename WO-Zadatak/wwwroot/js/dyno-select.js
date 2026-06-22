var globalSheets = Array.from(document.styleSheets).map(x => {

	try {
		if (x.cssRules == undefined) return null;
	} catch (e) {
		return null;
	}
	try {
		if (x.cssRules.length == 0) return null;
	} catch (e) {
		return null;
	}
	try {
		if (x.href == null && x.cssRules[0].selectorText != ":root") return null;
	} catch (e) {
		return null;
	}

	if (x.href != null)
		if (!x.href.includes('bootstrap') && !x.href.includes('css/site') && !x.href.includes('WO_Zadatak.styles')) return null;

	const sheet = new CSSStyleSheet();
	const css = Array.from(x.cssRules).map(rule => rule.cssText).join(' ');
	sheet.replaceSync(css);
	return sheet;

}).filter(x => x !== null);

const DynoSelectTemplate = document.createElement('template');
DynoSelectTemplate.innerHTML = `
	<link rel="stylesheet" href="/css/DynoSelect.css">
	<div class="dropdown-trigger"></div>
	<span class="content">Loading . . .</span>
	<div class="dropdown">
		<div class="dropdown-header">
			<input type="text" class="filter" placeholder="Filter..." data-lpignore="true" autocomplete="off">
			<div class="select-controls">
				<button class="sc-button btn-collapse-all" title="Collapse all">-</button>
				<span>/</span>
				<button class="sc-button btn-expand-all" title="Expand all">+</button>
				<div class="spacer" style="flex: 1"></div>
				<button class="sc-button btn-show-selected">View selected</button>
				
				<div class="spacer" style="flex: 1"></div>
				<button class="sc-button btn-deselect-all" title="Deselect all">☒</button>
				<span>/</span>
				<button class="sc-button btn-select-all" title="Select all">☑</button>
			</div>
		</div>
		<div class="options-container">
			<div class="list-items"></div>
			<button class="load-more">Load More</button>
		</div>
	</div>
	<div class="slot-container">
		<slot></slot>
	</div>
`;

class DynoSelect extends HTMLElement {

	Modes = {
		Static: "Static",
		Dynamic: "Dynamic"
	}

	DOM = {
		Content: null,
		Filter: null,
		Trigger: null,

		Dropdown: null,
		ListItems: null,
		LoadMoreButton: null,

		SelectControls: null,
		Buttons: {
			ExpandAll: null,
			CollapseAll: null,
			ShowSelected: null,
			DeselectAll: null,
			SelectAll: null
		}
	}

	Config = {
		Loaded: false,
		Autoload: false,
		ProcessValue: false,
		Hierarchy: false,
		SelectedOnly: false,
		Mode: this.Modes.Static,
		Multiple: false,
		Busy: false,
		FilterEnabled: false,
		DataFiltered: false,
		VisibilityObserver: null,
		ModifyingItem: false,
		Value: ""
	}

	Renderer = {
		PageSize: 25,
		CurrentIndex: 0
	}

	Data = {
		Raw: [],
		FlatMap: [],
		IdMap: {}
	}

	Filter = {
		Query: "",
		Indexes: [],
		InUse: false,
		Timer: null
	}

	Events = {
		change: null
	};

	Value = null;
	SelectedIds = [];

	AttributeValidation = {
		"mode": function (value) {
			if (value == null || value == undefined) return "Static";
			return value.toLowerCase() == "dynamic" ? "Dynamic" : "Static";
		},
		"autoload": function (value) {
			if (value == null || value == undefined) return true;
			return value.toLowerCase() !== "false";
		},
		"page-size": function (value) {
			if (value == null || value == undefined) return 25;
			var _pageSize = parseInt(value);
			return !isNaN(_pageSize) ? _pageSize : 25;
		},
		"filter": function (value) {
			if (value == null || value == undefined) return true;
			return value.toLowerCase() !== "false";
		},
		"hierarchy": function (value) {
			if (value == null || value == undefined) return false;
			return value.toLowerCase() !== "false";
		},
		"multiple": function (value) {
			if (value == null || value == undefined) return false;
			return value.toLowerCase() !== "false";
		},
		"value": function (value) {
			return value == null ? "" : value;
		}
	}

	AttributeAssignment = {
		"mode": function (value) {
			this.Config.Mode = value;
		}.bind(this),
		"autoload": function (value) {
			this.Config.Autoload = value;
		}.bind(this),
		"page-size": function (value) {
			this.Renderer.PageSize = value;
		}.bind(this),
		"filter": function (value) {
			this.Config.FilterEnabled = value;
		}.bind(this),
		"hierarchy": function (value) {
			this.Config.Hierarchy = value;
		}.bind(this),
		"multiple": function (value) {
			this.Config.Multiple = value;
		}.bind(this),
		"value": function (value) {
			this.Value = value;
			if (this.Config.Loaded) {
				if (!this.Config.ModifyingItem) {
					this.ProcessValueAttribute();
				}
			}
			else
				this.Config.ProcessValue = this.Value != "";
		}.bind(this)
	}

	static get observedAttributes() {
		return ['value', "mode", 'autoload', 'page-size', 'filter', 'hierarchy', 'multiple'];
	}

	constructor() {
		super();
		const shadow = this.attachShadow({ mode: 'open' });

		this.shadowRoot.adoptedStyleSheets.push(
			...globalSheets
		);

		shadow.appendChild(DynoSelectTemplate.content.cloneNode(true));
		this.setAttribute('tabindex', '0');
	}

	reInit() {
		const shadow = this.shadowRoot;

		shadow.innerHTML = "";
		shadow.appendChild(DynoSelectTemplate.content.cloneNode(true));

		this.connectedCallback();
		this.ProcessRawData();
	}

	bindEvent(event = "", callback = null) {
		this.Events[event.toLowerCase()] = callback;
	}

	connectedCallback() {
		this.DOM.Content = this.shadowRoot.querySelector('.content');
		this.DOM.Filter = this.shadowRoot.querySelector('.filter');
		this.DOM.Trigger = this.shadowRoot.querySelector('.dropdown-trigger');
		this.DOM.Dropdown = this.shadowRoot.querySelector('.dropdown');
		this.DOM.ListItems = this.shadowRoot.querySelector('.list-items');
		this.DOM.LoadMoreButton = this.shadowRoot.querySelector('.load-more');

		this.DOM.SelectControls = this.shadowRoot.querySelector('.select-controls');
		this.DOM.Buttons.ExpandAll = this.shadowRoot.querySelector('.btn-expand-all');
		this.DOM.Buttons.CollapseAll = this.shadowRoot.querySelector('.btn-collapse-all');
		this.DOM.Buttons.ShowSelected = this.shadowRoot.querySelector('.btn-show-selected');
		this.DOM.Buttons.DeselectAll = this.shadowRoot.querySelector('.btn-deselect-all');
		this.DOM.Buttons.SelectAll = this.shadowRoot.querySelector('.btn-select-all');

		this.AttributeAssignment["mode"](this.AttributeValidation["mode"](this.getAttribute('mode')));
		this.AttributeAssignment["autoload"](this.AttributeValidation["autoload"](this.getAttribute('autoload')));
		this.AttributeAssignment["page-size"](this.AttributeValidation["page-size"](this.getAttribute('page-size')));
		this.AttributeAssignment["filter"](this.AttributeValidation["filter"](this.getAttribute('filter')));
		this.AttributeAssignment["hierarchy"](this.AttributeValidation["hierarchy"](this.getAttribute('hierarchy')));
		this.AttributeAssignment["value"](this.AttributeValidation["value"](this.getAttribute('value')));

		if (this.Config.Mode == this.Modes.Static)
			this.MapSlottedOptions();

		if (this.Config.Hierarchy)
			this.DOM.ListItems.classList.add('hierarchy');

		this.DOM.Buttons.ExpandAll.style.display = this.Config.Hierarchy ? 'block' : 'none';
		this.DOM.Buttons.CollapseAll.style.display = this.Config.Hierarchy ? 'block' : 'none';

		this.DOM.Filter.style.display = this.Config.FilterEnabled ? 'block' : 'none';

		this.DOM.Buttons.DeselectAll.style.display = this.Config.Multiple ? 'block' : 'none';
		this.DOM.Buttons.SelectAll.style.display = this.Config.Multiple ? 'block' : 'none';
		this.DOM.Buttons.ShowSelected.style.display = this.Config.Multiple ? 'block' : 'none';

		this.CheckControlVisibility()

		this.Init();
	}

	onChange() {
		if (this.Events.change == null) return;
		if (this.Multiple)
			this.Events.change(this.SelectedIds);
		else
			this.Events.change(this.SelectedIds[0]);
	}

	CheckControlVisibility() {
		this.DOM.SelectControls.style.display = !this.Config.Hierarchy && !this.Config.Multiple ? 'none' : 'flex';
	}

	ToggleDropdown(Open = null) {

		if (Open == null) {
			this.DOM.Dropdown.classList.toggle('opened');

			if (this.DOM.Dropdown.classList.contains('opened')) {
				this.DOM.Dropdown.scrollTop = 0;

				if (this.Config.FilterEnabled)
					this.DOM.Filter.focus();

				this.dispatchEvent(new CustomEvent('opened', { detail: { opened: true } }));

				this.ResetFilter();
			}
			else {
				this.dispatchEvent(new CustomEvent('closed', { detail: { opened: false } }));
			}
			return;
		}

		if (Open) {
			this.DOM.Dropdown.classList.add('opened');
			this.DOM.Dropdown.scrollTop = 0;
			if (this.Config.FilterEnabled)
				this.DOM.Filter.focus();
			this.ResetFilter();
			this.dispatchEvent(new CustomEvent('opened', { detail: { opened: true } }));
		}
		else {
			this.DOM.Dropdown.classList.remove('opened');
			this.dispatchEvent(new CustomEvent('closed', { detail: { opened: false } }));
		}

	}

	Bind(data, selectedIds) {
		if (this.Config.Mode == this.Modes.Static)
			throw new Error("Cannot bind data in static mode");

		this.Data.Raw = data;
		this.SelectedIds = selectedIds || [];
		this.ProcessRawData();

		this.Config.Loaded = true;
		this.RenderContent();
	}

	Init() {
		this.DOM.Trigger.addEventListener('click', function () {
			this.ToggleDropdown();
		}.bind(this));

		this.DOM.Filter.addEventListener('input', function () {
			clearTimeout(this.Filter.Timer);
			this.Filter.Timer = setTimeout(function () {
				this.FilterData(this.DOM.Filter.value);
				this.dispatchEvent(new CustomEvent('input', { detail: { query: this.Filter.Query, count: this.Filter.Indexes.length } }));
			}.bind(this), 50);
		}.bind(this));

		this.DOM.LoadMoreButton.addEventListener('click', function () {
			this.RenderNext();
		}.bind(this));

		this.Config.VisibilityObserver = new IntersectionObserver(function (entries) {
			entries.forEach(entry => {
				if (entry.isIntersecting && this.Config.Autoload) {
					this.RenderNext();
				}
			});
		}.bind(this), {
			root: null,
			rootMargin: '0px',
			threshold: 0.5
		});

		this.Config.VisibilityObserver.observe(this.DOM.LoadMoreButton);

		window.addEventListener('scroll', () => {
			this.ToggleDropdown(false);
		});

		document.addEventListener('click', (event) => {
			if (event.target == this) return;
			const target = event.target;
			if (target !== this.DOM.Trigger && !this.DOM.Trigger.contains(target) && target !== this.DOM.Dropdown && !this.DOM.Dropdown.contains(target)) {
				this.ToggleDropdown(false);
			}
		});

		document.addEventListener('focusout', (event) => {
			if (event.target == this) return;
			const target = event.target;
			if (target !== this.DOM.Trigger && !this.DOM.Trigger.contains(target) && target !== this.DOM.Dropdown && !this.DOM.Dropdown.contains(target)) {
				this.ToggleDropdown(false);
			}
		});

		this.DOM.Buttons.ExpandAll.addEventListener('click', function () {
			this.ExpandAll();
		}.bind(this));

		this.DOM.Buttons.CollapseAll.addEventListener('click', function () {
			this.CollapseAll();
		}.bind(this));

		this.DOM.Buttons.ShowSelected.addEventListener('click', function () {
			this.ToggleShowSelected();
		}.bind(this));

		this.DOM.Buttons.DeselectAll.addEventListener('click', function () {
			this.DeselectAll();
			this.onChange();
		}.bind(this));

		this.DOM.Buttons.SelectAll.addEventListener('click', function () {
			this.SelectAll();
			this.onChange();
		}.bind(this));
	}

	ExpandAll() {
		this.Data.Raw.filter(x => Array.isArray(x.Children)).forEach(function (item) {
			item.ChildrenVisible = true;
		}.bind(this));

		this.CreateFlatMap();
		this.LoadData();
	}

	CollapseAll() {
		this.Data.Raw.filter(x => Array.isArray(x.Children)).forEach(function (item) {
			item.ChildrenVisible = false;
		}.bind(this));

		this.CreateFlatMap();
		this.LoadData();
	}

	ToggleShowSelected() {
		this.Config.SelectedOnly = !this.Config.SelectedOnly;

		this.DOM.Buttons.CollapseAll.disabled = this.Config.SelectedOnly;
		this.DOM.Buttons.ExpandAll.disabled = this.Config.SelectedOnly;
		this.DOM.Buttons.SelectAll.disabled = this.Config.SelectedOnly;
		this.DOM.Buttons.ShowSelected.classList.toggle('enabled');

		if (this.Config.SelectedOnly)
			this.Data.FlatMap = this.SelectedIds.map(function (id) { return this.Data.IdMap[id].Id; }.bind(this));
		else
			this.CreateFlatMap();

		if (this.Filter.InUse)
			this.FilterData(this.Filter.Query);
		else
			this.LoadData();
	}

	SelectAll() {
		this.Config.ModifyingItem = true;
		if (this.Filter.InUse)
			this.SelectedIds = this.Filter.Indexes.map(function (x) { return this.Data.FlatMap[x]; }.bind(this));
		else
			this.SelectedIds = this.Data.FlatMap.map(function (x) { return this.Data.IdMap[x].Id; }.bind(this));

		this.setAttribute('value', this.SelectedIds.join(','));
		this.RenderContent();
		this.LoadData();
		this.Config.ModifyingItem = false;
	}

	DeselectAll() {
		this.Config.ModifyingItem = true;
		this.SelectedIds = [];
		this.setAttribute('value', "");
		this.RenderContent();

		if (this.Config.SelectedOnly)
			this.ToggleShowSelected();
		else
			this.LoadData();
		this.Config.ModifyingItem = false;
	}

	ProcessValueAttribute(initialLoad = false) {
		if (!initialLoad)
			this.SelectedIds = this.Value.split(',').filter(x => x != "").map(function (x) { return parseInt(x); });

		for (var i = 0; i < this.SelectedIds.length; i++) {
			if (!this.Data.IdMap[this.SelectedIds[i]]) {
				this.SelectedIds.splice(i, 1);
				i--;
			}
		}

		if (this.Config.Multiple) {
			for (var i = 0; i < this.SelectedIds.length; i++) {
				this.SelectItem(this.Data.IdMap[this.SelectedIds[i]]);
			}
		}
		else {
			if (this.SelectedIds.length > 0) {
				this.SelectItem(this.Data.IdMap[this.SelectedIds[0]]);
			}
		}

		this.setAttribute('value', this.SelectedIds.join(','));

		this.RenderContent();
	}

	ResetFilter() {
		this.Filter.Query = "";
		this.DOM.Filter.value = "";
		this.Filter.Indexes = [];
		this.Filter.InUse = false;
		this.Config.Busy = false;
		this.LoadData();
	}

	FilterData(prompt) {

		var timestamp = new Date().getTime();
		this.Config.Busy = true;
		if (prompt == null || prompt == undefined || prompt == "") {
			var wasFilterInUse = this.Filter.InUse ? true : false;
			this.ResetFilter();
			if (!wasFilterInUse)
				this.CreateFlatMap();
			this.LoadData();
			return;
		}

		if (!this.Filter.InUse)
			this.CreateFlatMap();

		this.Filter.InUse = true;

		this.Filter.Indexes = this.Data.FlatMap.map(function (e, i) {
			return this.Data.IdMap[e].Text.toLowerCase().indexOf(prompt.toLowerCase()) > -1 ? i : null;
		}.bind(this)).filter(function (e) {
			return e != null;
		});
		this.Filter.Query = prompt;
		this.Config.Busy = false;



		this.LoadData();
	}

	LoadData() {
		this.DOM.LoadMoreButton.style.display = 'block';
		this.Renderer.CurrentIndex = 0;
		this.DOM.ListItems.innerHTML = "";
		this.RenderNext();
	}

	RenderNext(ItemCount = this.Renderer.PageSize) {
		if (this.Config.Busy) return;

		var timestamp = new Date().getTime();

		if (this.Filter.InUse) {
			if (this.Renderer.CurrentIndex < this.Filter.Indexes.length) {
				for (var i = 0; i < ItemCount; i++) {
					this.DOM.ListItems.appendChild(this.AddItem(this.Renderer.CurrentIndex, this.Data.IdMap[this.Data.FlatMap[this.Filter.Indexes[this.Renderer.CurrentIndex]]]));
					this.Renderer.CurrentIndex++;
					if (this.Renderer.CurrentIndex >= this.Filter.Indexes.length) {
						this.DisableAutoLoad();
						break;
					}
				}
			} else {
				this.DisableAutoLoad();
			}
		} else {
			if (this.Renderer.CurrentIndex < this.Data.FlatMap.length) {
				for (var i = 0; i < ItemCount; i++) {
					this.DOM.ListItems.appendChild(this.AddItem(this.Renderer.CurrentIndex, this.Data.IdMap[this.Data.FlatMap[this.Renderer.CurrentIndex]]));
					this.Renderer.CurrentIndex++;
					if (this.Renderer.CurrentIndex >= this.Data.FlatMap.length) {
						this.DisableAutoLoad();
						break;
					}
				}
			} else {
				this.DisableAutoLoad();
			}
		}


	}

	DisableAutoLoad() {
		this.DOM.LoadMoreButton.style.display = 'none';
	}

	AddItem(index, data) {
		const item = document.createElement('div');
		item.classList.add('item-container');
		if (this.SelectedIds.includes(data.Id))
			item.classList.add('selected');

		var text = `${data.Text}`;
		if (this.Filter.InUse)
			text = text.replace(new RegExp(this.Filter.Query, 'gi'), (match) => `<span class="highlight">${match}</span>`);


		if (Array.isArray(data.Children) && !this.Filter.InUse && !this.Config.SelectedOnly) {
			const toggle = document.createElement('span');
			toggle.classList.add('toggle-children');
			toggle.innerHTML = data.ChildrenVisible ? "-" : "+";
			toggle.style.left = `${1 + data.Level * 15}px`;

			toggle.addEventListener('click', function (e) {
				e.stopPropagation();
				this.ToggleChildrenVisibility(data, index);
			}.bind(this));

			item.appendChild(toggle);
		}

		const paragraph = document.createElement('p');
		paragraph.style.paddingLeft = `${data.Level * 15 + 5}px`;
		paragraph.innerHTML = text;

		item.appendChild(paragraph);

		item.dataset.index = index;
		item.dataset.id = data.Id;
		item.dataset.level = data.Level;
		item.dataset.parent = data.ParentId;

		item.addEventListener('click', function (e) {
			this.SelectItem(data, item);

			if (!this.Config.Multiple) {
				this.dispatchEvent(new CustomEvent('change', { detail: { value: data } }));
				this.ToggleDropdown(false);
			}
			else {
				this.dispatchEvent(new CustomEvent('change', { detail: { value: data, selected: this.SelectedIds.indexOf(data.Id) > -1 } }));
			}

		}.bind(this));
		return item;
	}


	ToggleChildrenVisibility(data, index) {
		data.ChildrenVisible = !data.ChildrenVisible;

		this.CreateFlatMap();

		var ItemsToReRender = this.Renderer.CurrentIndex - index - (data.ChildrenVisible ? 1 : data.Children.length - 1);

		const listItems = Array.from(this.DOM.ListItems.children);
		listItems.forEach(item => {
			if (item.dataset.index < index) return;
			item.remove();
		});

		this.DOM.LoadMoreButton.style.display = 'block';
		this.Renderer.CurrentIndex = index;

		this.RenderNext(ItemsToReRender <= this.Renderer.PageSize ? ItemsToReRender : this.Renderer.PageSize);
	}

	SelectItem(data, item = null) {
		this.Config.ModifyingItem = true;
		if (!this.Config.Multiple) {
			this.SelectedIds = [data.Id];
			this.setAttribute('value', data.Id);
			this.RenderContent();
		}
		else {
			if (this.SelectedIds.includes(data.Id)) {
				if (item != null) item.classList.remove('selected');
				this.SelectedIds.splice(this.SelectedIds.indexOf(data.Id), 1);
			}
			else {
				if (item != null) item.classList.add('selected');
				this.SelectedIds.push(data.Id);
			}

			this.setAttribute('value', this.SelectedIds.join(','));
			this.RenderContent();
		}

		this.onChange();
		this.Config.ModifyingItem = false;

	}

	MapSlottedOptions() {
		const slot = this.shadowRoot.querySelector('slot');

		const options = slot.assignedElements().filter(el => el.tagName === 'OPTION');

		options.forEach(option => {

			var obj = {
				Id: option.value,
				Text: option.textContent,
				ParentId: null
			}

			this.Data.Raw.push(obj);
		});

		this.ProcessRawData();
		if (this.Config.ProcessValue)
			this.ProcessValueAttribute();

		this.Config.Loaded = true;

		this.RenderContent();
	}

	RenderContent() {
		if (this.Config.Multiple) {
			this.DOM.Content.innerHTML = this.SelectedIds.length > 0 ? `${this.SelectedIds.length} odabran${this.SelectedIds.length == 1 ? "a" : "e"} stavk${this.SelectedIds.length == 1 ? "a" : "e"}` : "Nema odabranih stavki";

		}
		else {
			if (this.SelectedIds.length > 0) {
				this.DOM.Content.innerHTML = this.Data.IdMap[this.SelectedIds].Text;
			}
			else {
				this.DOM.Content.innerHTML = "";
			}
		}
	}

	ProcessRawData() {

		var timestamp = new Date().getTime();

		this.Config.Busy = true;

		this.Data.IdMap = {};
		for (var i = 0; i < this.Data.Raw.length; i++) {
			if (this.Data.Raw[i].ChildrenVisible != undefined) delete (this.Data.Raw[i].ChildrenVisible);
			if (this.Data.Raw[i].Level != undefined) delete (this.Data.Raw[i].Level);
			if (this.Data.Raw[i].Parent != undefined) delete (this.Data.Raw[i].Parent);
			if (this.Data.Raw[i].Children != undefined) delete (this.Data.Raw[i].Children);

			this.Data.IdMap[this.Data.Raw[i].Id] = this.Data.Raw[i];
		}

		for (var i = 0; i < this.Data.Raw.length; i++) {
			if (this.Data.Raw[i].ParentId != null && this.Config.Hierarchy) {
				this.Data.Raw[i].Parent = this.Data.IdMap[this.Data.Raw[i].ParentId];
				this.Data.Raw[i].Parent.ChildrenVisible = false;
				if (!this.Data.IdMap[this.Data.Raw[i].ParentId].Children)
					this.Data.IdMap[this.Data.Raw[i].ParentId].Children = [];

				this.Data.IdMap[this.Data.Raw[i].ParentId].Children.push(this.Data.Raw[i]);
			}
			else {
				this.Data.Raw[i].Parent = null;
				this.Data.Raw[i].Level = 0;
			}
		}

		this.Data.Raw.filter(x => x.Parent != null).forEach(function (item) {
			var level = 1;
			var parent = item.Parent;
			while (parent.Parent != null) {
				level++;
				parent = parent.Parent;
			}
			item.Level = level;
		});

		this.CreateFlatMap();

		this.Config.Busy = false;

	}

	CreateFlatMap() {
		if (this.Config.SelectedOnly) {
			this.Data.FlatMap = this.SelectedIds.map(function (id) { return this.Data.IdMap[id].Id; }.bind(this));
			return;
		}
		if (this.Config.Mode == this.Modes.Static)
			this.Data.FlatMap = this.Data.Raw.map(function (item) { return item.Id; });
		else {
			this.Data.FlatMap = [];
			this.Data.Raw.filter(x => x.Parent == null).forEach(function (item) {
				this.Data.FlatMap.push(...this.GetChildrenIdsToSplice(item));
			}.bind(this));
		}
	}

	GetChildrenIdsToSplice(item) {
		var ids = [];
		ids.push(item.Id);
		if (item.Children && (item.ChildrenVisible || this.Filter.InUse)) {
			item.Children.forEach(function (child) {
				ids.push(...this.GetChildrenIdsToSplice(child));
			}.bind(this));
		}
		return ids;
	}

	attributeChangedCallback(name, oldValue, newValue) {
		if (oldValue === newValue) return;
		if (this.AttributeAssignment[name]) {
			this.AttributeAssignment[name](this.AttributeValidation[name] ? this.AttributeValidation[name](newValue) : newValue);
		}
	}

}

customElements.define('dyno-select', DynoSelect);