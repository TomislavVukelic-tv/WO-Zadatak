
function escapeHtml(value) {
	return String(value ?? "").replace(/[&<>]/g, (ch) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;" }[ch]));
}
	
function formatAmount(value) {
	return Number(value).toFixed(2);
}

function formatDateTime(value) {
	return new Date(value).toISOString().slice(0, 16).replace("T", " ");
}

function detailRow(label, value) {
	return `<dt class="col-5">${label}</dt><dd class="col-7">${value}</dd>`;
}