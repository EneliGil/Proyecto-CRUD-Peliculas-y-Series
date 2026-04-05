
const API = "https://localhost:7272/api/PeliculaSerie";

async function obtenerPeliculas() {
    const res = await fetch(API);
    const data = await res.json();

    const lista = document.getElementById("listaPeliculas");
    lista.innerHTML = "";

    data.forEach(p => {
        lista.innerHTML += `
            <div class="card">
                <h3>${p.titulo}</h3>
                <p><strong>Género:</strong> ${p.genero}</p>
                <p><strong>Tipo:</strong> ${p.tipo}</p>
                <p><strong>Estado:</strong> ${p.estado}</p>
                <p><strong>Plataforma:</strong> ${p.plataforma}</p>
                <div class="botones">
                    <button class="btn-editar" onclick="editarPelicula(${p.id}, '${p.titulo}', '${p.genero}', '${p.tipo}', '${p.estado}', '${p.plataforma}')">Editar</button>
                    <button class="btn-eliminar" onclick="eliminarPelicula(${p.id})">Eliminar</button>
                </div>
            </div>
        `;
    });
}

async function guardarPeliculaSerie() {
    const id = document.getElementById("id").value;
    const titulo = document.getElementById("titulo").value;
    const genero = document.getElementById("genero").value;
    const tipo = document.getElementById("tipo").value;
    const estado = document.getElementById("estado").value;
    const plataforma = document.getElementById("plataforma").value;

    const pelicula = {
        id: id ? parseInt(id) : 0,
        titulo,
        genero,
        tipo,
        estado,
        plataforma
    };

    if (id) {
        await fetch(`${API}/${id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(pelicula)
        });
    } else {
        await fetch(API, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(pelicula)
        });
    }

    limpiarFormulario();
    obtenerPeliculas();
}

function editarPelicula(id, titulo, genero, tipo, estado, plataforma) {
    document.getElementById("id").value = id;
    document.getElementById("titulo").value = titulo;
    document.getElementById("genero").value = genero;
    document.getElementById("tipo").value = tipo;
    document.getElementById("estado").value = estado;
    document.getElementById("plataforma").value = plataforma;

    document.getElementById("btnGuardar").textContent = "Actualizar";
    document.getElementById("btnCancelar").style.display = "inline-block";
}

async function eliminarPelicula(id) {
    await fetch(`${API}/${id}`, {
        method: "DELETE"
    });

    obtenerPeliculas();
}

function cancelarEdicion() {
    limpiarFormulario();
}

function limpiarFormulario() {
    document.getElementById("id").value = "";
    document.getElementById("titulo").value = "";
    document.getElementById("genero").value = "";
    document.getElementById("tipo").value = "Película";
    document.getElementById("estado").value = "Pendiente";
    document.getElementById("plataforma").value = "";

    document.getElementById("btnGuardar").textContent = "Agregar";
    document.getElementById("btnCancelar").style.display = "none";
}

obtenerPeliculas();