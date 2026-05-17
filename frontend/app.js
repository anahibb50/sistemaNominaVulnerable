const API_BASE_URL = "http://localhost:5068";

const state = {
    token: localStorage.getItem("autonomina_token"),
    rol: localStorage.getItem("autonomina_rol"),
    username: localStorage.getItem("autonomina_username")
};

const loginView = document.getElementById("login-view");
const empleadoView = document.getElementById("empleado-view");
const adminView = document.getElementById("admin-view");
const messageBox = document.getElementById("message-box");

document.getElementById("login-btn").addEventListener("click", login);
document.getElementById("registrar-asistencia-btn").addEventListener("click", registrarAsistencia);
document.getElementById("actualizar-salario-btn").addEventListener("click", actualizarSalario);
document.querySelectorAll("[data-logout='true']").forEach(button => button.addEventListener("click", logout));

document.addEventListener("DOMContentLoaded", () => {
    if (state.token && state.rol) {
        renderByRole();
    } else {
        showLogin();
    }
});

async function login() {
    const username = document.getElementById("username").value.trim();
    const password = document.getElementById("password").value.trim();

    try {
        const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username, password })
        });

        const data = await response.json();
        if (!response.ok) {
            throw new Error(data.mensaje || "No fue posible iniciar sesion.");
        }

        state.token = data.token;
        state.rol = data.rol;
        state.username = data.username;

        localStorage.setItem("autonomina_token", data.token);
        localStorage.setItem("autonomina_rol", data.rol);
        localStorage.setItem("autonomina_username", data.username);

        showMessage(`Sesion iniciada como ${data.username}.`, "success");
        renderByRole();
    } catch (error) {
        showMessage(error.message, "error");
    }
}

function logout() {
    localStorage.removeItem("autonomina_token");
    localStorage.removeItem("autonomina_rol");
    localStorage.removeItem("autonomina_username");
    state.token = null;
    state.rol = null;
    state.username = null;
    showLogin();
}

async function renderByRole() {
    if (state.rol === "ADMINISTRADOR") {
        showAdmin();
        await Promise.all([cargarEmpleados(), cargarAuditoria(), cargarAsistenciasAdmin()]);
        return;
    }

    showEmpleado();
    await Promise.all([cargarPerfil(), cargarMisAsistencias()]);
}

function showLogin() {
    loginView.classList.remove("hidden");
    empleadoView.classList.add("hidden");
    adminView.classList.add("hidden");
}

function showEmpleado() {
    loginView.classList.add("hidden");
    empleadoView.classList.remove("hidden");
    adminView.classList.add("hidden");
}

function showAdmin() {
    loginView.classList.add("hidden");
    empleadoView.classList.add("hidden");
    adminView.classList.remove("hidden");
}

async function cargarPerfil() {
    const data = await apiFetch("/api/empleado/perfil");
    document.getElementById("empleado-bienvenida").textContent = `Bienvenido, ${data.nombres} ${data.apellidos}`;
    document.getElementById("perfil-card").innerHTML = `
        <p><strong>Nombre:</strong> ${data.nombres} ${data.apellidos}</p>
        <p><strong>Cargo:</strong> ${data.cargo}</p>
        <p><strong>Departamento:</strong> ${data.departamento}</p>
        <p><strong>Salario:</strong> $${Number(data.salario).toFixed(2)}</p>
    `;
}

async function registrarAsistencia() {
    await apiFetch("/api/asistencia/registrar", { method: "POST" });
    showMessage("Asistencia registrada.", "success");
    await cargarMisAsistencias();
}

async function cargarMisAsistencias() {
    const rows = await apiFetch("/api/asistencia/mis-registros");
    document.getElementById("mis-asistencias-body").innerHTML = rows.map(row => `
        <tr>
            <td>${row.id}</td>
            <td>${formatDate(row.fechaHoraEntrada)}</td>
            <td>${row.fechaHoraSalida ? formatDate(row.fechaHoraSalida) : "-"}</td>
            <td>${row.observacion ?? "-"}</td>
            <td>${row.estado}</td>
        </tr>
    `).join("");
}

async function cargarEmpleados() {
    const rows = await apiFetch("/api/admin/empleados");
    document.getElementById("empleados-body").innerHTML = rows.map(row => `
        <tr>
            <td>${row.id}</td>
            <td>${row.username}</td>
            <td>${row.nombres} ${row.apellidos}</td>
            <td>${row.cargo}</td>
            <td>${row.departamento}</td>
            <td>$${Number(row.salario).toFixed(2)}</td>
            <td>${row.estado}</td>
        </tr>
    `).join("");
}

async function actualizarSalario() {
    const empleadoId = document.getElementById("empleado-id-salario").value;
    const nuevoSalario = document.getElementById("nuevo-salario").value;

    await apiFetch(`/api/admin/empleados/${empleadoId}/salario`, {
        method: "PUT",
        body: JSON.stringify({ nuevoSalario: Number(nuevoSalario) })
    });

    showMessage("Salario actualizado.", "success");
    await Promise.all([cargarEmpleados(), cargarAuditoria()]);
}

async function cargarAuditoria() {
    const rows = await apiFetch("/api/admin/auditoria");
    document.getElementById("auditoria-body").innerHTML = rows.map(row => `
        <tr>
            <td>${formatDate(row.fechaHora)}</td>
            <td>${row.username}</td>
            <td>${row.rol}</td>
            <td>${row.accion}</td>
            <td>${row.modulo}</td>
            <td>${row.descripcion}</td>
        </tr>
    `).join("");
}

async function cargarAsistenciasAdmin() {
    const rows = await apiFetch("/api/admin/asistencias");
    document.getElementById("admin-asistencias-body").innerHTML = rows.map(row => `
        <tr>
            <td>${row.id}</td>
            <td>${row.empleado}</td>
            <td>${row.username}</td>
            <td>${formatDate(row.fechaHoraEntrada)}</td>
            <td>${row.estado}</td>
            <td>
                <button type="button" onclick="eliminarAsistencia(${row.id})">Eliminar logicamente</button>
            </td>
        </tr>
    `).join("");
}

async function eliminarAsistencia(id) {
    await apiFetch(`/api/admin/asistencias/${id}`, { method: "DELETE" });
    showMessage(`Asistencia ${id} eliminada logicamente.`, "success");
    await Promise.all([cargarAsistenciasAdmin(), cargarAuditoria()]);
}

async function apiFetch(path, options = {}) {
    const response = await fetch(`${API_BASE_URL}${path}`, {
        ...options,
        headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${state.token}`,
            ...(options.headers || {})
        }
    });

    const text = await response.text();
    const data = text ? JSON.parse(text) : null;

    if (!response.ok) {
        throw new Error(data?.mensaje || "Error inesperado en la API.");
    }

    return data;
}

function formatDate(value) {
    return new Date(value).toLocaleString("es-EC");
}

function showMessage(message, type) {
    messageBox.textContent = message;
    messageBox.className = `message-box ${type}`;
    setTimeout(() => messageBox.classList.add("hidden"), 3000);
}
