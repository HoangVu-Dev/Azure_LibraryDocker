// Gọi API qua đường dẫn tương đối /api/...
// Nginx sẽ chuyển các request này tới container backend (không cần CORS).
const API = "/api";

const $ = (id) => document.getElementById(id);

function showMessage(text, ok = true) {
  const el = $("message");
  el.textContent = text;
  el.className = ok ? "ok" : "error";
}

// Đọc thông báo lỗi từ API (dạng { message } hoặc { errors })
async function readError(res) {
  try {
    const data = await res.json();
    if (data.message) return data.message;
    if (data.errors) return Object.values(data.errors).flat().join(" ");
  } catch { /* bỏ qua */ }
  return `Lỗi HTTP ${res.status}`;
}

const escapeHtml = (s) =>
  String(s).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));

// ---------- Thể loại ----------
async function loadCategories() {
  const res = await fetch(`${API}/Categories`);
  if (!res.ok) throw new Error(await readError(res));
  const categories = await res.json();
  $("category").innerHTML = categories.length
    ? categories.map((c) => `<option value="${c.id}">${escapeHtml(c.name)}</option>`).join("")
    : `<option value="">(Chưa có thể loại, hãy thêm ở trên)</option>`;
}

$("category-form").addEventListener("submit", async (e) => {
  e.preventDefault();
  const res = await fetch(`${API}/Categories`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ name: $("category-name").value }),
  });
  if (!res.ok) return showMessage(await readError(res), false);
  $("category-form").reset();
  showMessage("Đã thêm thể loại.");
  await loadCategories();
});

// ---------- Bài 1: hiển thị danh sách sách ----------
async function loadBooks() {
  const res = await fetch(`${API}/Books`);
  if (!res.ok) throw new Error(await readError(res));
  const books = await res.json();
  $("book-list").innerHTML = books.length
    ? books.map((b) => `
        <tr>
          <td>${b.id}</td>
          <td>${escapeHtml(b.title)}</td>
          <td>${escapeHtml(b.author)}</td>
          <td class="num">${Number(b.price).toLocaleString("vi-VN")}</td>
          <td class="num">${b.quantity}</td>
          <td>${escapeHtml(b.categoryName)}</td>
          <td><button class="danger" data-id="${b.id}" data-title="${escapeHtml(b.title)}">Xóa</button></td>
        </tr>`).join("")
    : `<tr><td colspan="7">Chưa có sách nào.</td></tr>`;
}

// ---------- Bài 1: thêm sách ----------
$("book-form").addEventListener("submit", async (e) => {
  e.preventDefault();
  const book = {
    title: $("title").value,
    author: $("author").value,
    price: Number($("price").value),
    quantity: Number($("quantity").value),
    categoryId: Number($("category").value),
  };
  const res = await fetch(`${API}/Books`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(book),
  });
  if (!res.ok) return showMessage(await readError(res), false);
  $("book-form").reset();
  showMessage(`Đã thêm sách "${book.title}".`);
  await loadBooks();
});

// ---------- Bài 1: xóa sách ----------
$("book-list").addEventListener("click", async (e) => {
  const btn = e.target.closest("button[data-id]");
  if (!btn) return;
  if (!confirm(`Xóa sách "${btn.dataset.title}"?`)) return;
  const res = await fetch(`${API}/Books/${btn.dataset.id}`, { method: "DELETE" });
  if (!res.ok) return showMessage(await readError(res), false);
  showMessage(`Đã xóa sách "${btn.dataset.title}".`);
  await loadBooks();
});

$("reload").addEventListener("click", () => loadBooks().catch((err) => showMessage(err.message, false)));

// Tải dữ liệu khi mở trang
Promise.all([loadCategories(), loadBooks()])
  .catch((err) => showMessage("Không kết nối được Backend: " + err.message, false));
