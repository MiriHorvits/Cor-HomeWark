let currentUser = null;
let users = [];
let flights = [];

const loginView = document.querySelector("#loginView");
const dashboardView = document.querySelector("#dashboardView");
const loginForm = document.querySelector("#loginForm");
const loginError = document.querySelector("#loginError");
const userDialog = document.querySelector("#userDialog");
const userForm = document.querySelector("#userForm");

async function api(path, options = {}) {
  const response = await fetch(path, {
    ...options,
    headers: { "Content-Type": "application/json", ...options.headers }
  });
  if (response.status === 401) {
    showLogin();
  }
  if (!response.ok) {
    throw new Error(await response.text());
  }
  if (response.status === 204) return null;
  return response.json();
}

function showLogin() {
  currentUser = null;
  loginView.hidden = false;
  dashboardView.hidden = true;
}

function showDashboard() {
  loginView.hidden = true;
  dashboardView.hidden = false;
  document.querySelector("#userBadge").innerHTML =
    `<strong>${escapeHtml(currentUser.displayName)}</strong><br><span>${escapeHtml(currentUser.role)}</span>`;
  document.querySelectorAll("[data-admin-only]").forEach(element => {
    element.hidden = currentUser.role !== "Admin";
  });
  loadFlights();
}

loginForm.addEventListener("submit", async event => {
  event.preventDefault();
  loginError.textContent = "";
  try {
    currentUser = await api("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({
        username: document.querySelector("#username").value,
        password: document.querySelector("#password").value
      })
    });
    showDashboard();
  } catch (error) {
    loginError.textContent = error.message || "הכניסה נכשלה";
  }
});

document.querySelector("#logoutButton").addEventListener("click", async () => {
  await api("/api/auth/logout", { method: "POST", body: "{}" });
  showLogin();
});

async function checkSession() {
  try {
    currentUser = await api("/api/auth/me");
    showDashboard();
  } catch {
    showLogin();
  }
}

async function loadFlights() {
  try {
    flights = await api("/api/flights");
    renderFlights();
  } catch (error) {
    document.querySelector("#flightGrid").innerHTML =
      `<p class="error">${escapeHtml(error.message)}</p>`;
  }
}

function renderFlights() {
  const term = document.querySelector("#flightSearch").value.trim().toLowerCase();
  const visible = flights.filter(flight =>
    `${flight.airline} ${flight.flightNumber} ${flight.origin} ${flight.destination}`
      .toLowerCase().includes(term));

  document.querySelector("#flightGrid").innerHTML = visible.map(flight => `
    <article class="flight-card">
      <h3>${escapeHtml(flight.airline)} · ${escapeHtml(flight.flightNumber)}</h3>
      <div class="route"><strong>${escapeHtml(flight.origin)}</strong><span>→</span><strong>${escapeHtml(flight.destination)}</strong></div>
      <p>${escapeHtml(new Date(flight.departureTime).toLocaleString())}</p>
      <p>מחיר: $${Number(flight.price).toFixed(2)} · מושבים: ${flight.availableSeats}</p>
    </article>
  `).join("") || "<p>לא נמצאו טיסות.</p>";
}

document.querySelector("#flightSearch").addEventListener("input", renderFlights);

document.querySelectorAll(".nav-button").forEach(button => {
  button.addEventListener("click", () => {
    document.querySelectorAll(".nav-button").forEach(item => item.classList.remove("active"));
    button.classList.add("active");
    document.querySelectorAll(".view").forEach(view => view.hidden = true);
    document.querySelector(`#${button.dataset.view}`).hidden = false;
    document.querySelector("#pageTitle").textContent =
      button.dataset.view === "usersView" ? "ניהול משתמשים" : "טיסות";
    if (button.dataset.view === "usersView") loadUsers();
  });
});

async function loadUsers() {
  try {
    users = await api("/api/users");
    renderUsers();
  } catch (error) {
    document.querySelector("#usersTable").innerHTML =
      `<tr><td colspan="5" class="error">${escapeHtml(error.message)}</td></tr>`;
  }
}

function renderUsers() {
  const term = document.querySelector("#userSearch").value.trim().toLowerCase();
  const visible = users.filter(user =>
    `${user.username} ${user.displayName} ${user.role}`.toLowerCase().includes(term));
  document.querySelector("#usersTable").innerHTML = visible.map(user => `
    <tr>
      <td>${escapeHtml(user.username)}</td>
      <td>${escapeHtml(user.displayName)}</td>
      <td><span class="role">${escapeHtml(user.role)}</span></td>
      <td>${user.isActive ? "פעיל" : "לא פעיל"}</td>
      <td>
        <div class="row-actions">
          <button class="ghost" onclick="openUserDialog(${user.id})">עריכה</button>
          <button class="danger" onclick="deleteUser(${user.id})">מחיקה</button>
        </div>
      </td>
    </tr>
  `).join("");
}

document.querySelector("#userSearch").addEventListener("input", renderUsers);
document.querySelector("#addUserButton").addEventListener("click", () => openUserDialog());
document.querySelector("#cancelUserDialog").addEventListener("click", () => userDialog.close());

function openUserDialog(id) {
  document.querySelector("#userFormError").textContent = "";
  const user = id ? users.find(item => item.id === id) : null;
  document.querySelector("#userDialogTitle").textContent = user ? "עריכת משתמש" : "הוספת משתמש";
  document.querySelector("#userId").value = user?.id ?? "";
  document.querySelector("#editUsername").value = user?.username ?? "";
  document.querySelector("#editDisplayName").value = user?.displayName ?? "";
  document.querySelector("#editPassword").value = "";
  document.querySelector("#editPassword").required = !user;
  document.querySelector("#passwordHint").textContent = user ? "(השאר ריק ללא שינוי)" : "(חובה)";
  document.querySelector("#editRole").value = user?.role ?? "Customer";
  document.querySelector("#editActive").checked = user?.isActive ?? true;
  userDialog.showModal();
}

userForm.addEventListener("submit", async event => {
  event.preventDefault();
  document.querySelector("#userFormError").textContent = "";
  const id = document.querySelector("#userId").value;
  const body = {
    username: document.querySelector("#editUsername").value,
    displayName: document.querySelector("#editDisplayName").value,
    role: document.querySelector("#editRole").value,
    isActive: document.querySelector("#editActive").checked
  };
  const password = document.querySelector("#editPassword").value;
  if (password) body.password = password;
  if (!id) body.password = password;

  try {
    await api(id ? `/api/users/${id}` : "/api/users", {
      method: id ? "PUT" : "POST",
      body: JSON.stringify(body)
    });
    userDialog.close();
    await loadUsers();
  } catch (error) {
    document.querySelector("#userFormError").textContent = error.message;
  }
});

async function deleteUser(id) {
  if (!confirm("למחוק את המשתמש?")) return;
  try {
    await api(`/api/users/${id}`, { method: "DELETE" });
    await loadUsers();
  } catch (error) {
    alert(error.message);
  }
}

function escapeHtml(value) {
  return String(value).replace(/[&<>"']/g, character => ({
    "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#039;"
  })[character]);
}

checkSession();
