(function () {
  const $ = (id) => document.getElementById(id);
  const money = (n) => (n == null || n === "" ? "" : Number(n).toLocaleString("es-DO", { style: "currency", currency: "DOP" }));
  const esc = (s) => String(s ?? "").replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));

  function isoToLocalInput(iso) {
    if (!iso) return "";
    const d = new Date(iso);
    if (isNaN(d)) return "";
    const p = (n) => String(n).padStart(2, "0");
    return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:${p(d.getMinutes())}`;
  }
  const localInputToIso = (v) => (v ? new Date(v).toISOString() : null);
  const fmtDate = (iso) => (iso ? new Date(iso).toLocaleString("es-DO", { dateStyle: "medium", timeStyle: "short" }) : "");

  // ---------- Definición de cada sección ----------
  // type: text | number | email | tel | datetime | select (ref = recurso de donde salen las opciones)
  const SECTIONS = {
    Salones: {
      label: "Salones", singular: "salón", nuevo: "Nuevo",
      fields: [
        { key: "nombre", label: "Nombre", type: "text", required: true },
        { key: "capacidad", label: "Capacidad (personas)", type: "number", required: true, min: 1, step: 1 },
        { key: "precioBase", label: "Precio base", type: "number", required: true, min: 0, step: "0.01", format: money }
      ]
    },
    Clientes: {
      label: "Clientes", singular: "cliente", nuevo: "Nuevo",
      fields: [
        { key: "nombre", label: "Nombre", type: "text", required: true },
        { key: "telefono", label: "Teléfono", type: "tel" },
        { key: "correo", label: "Correo", type: "email" }
      ]
    },
    Eventos: {
      label: "Eventos", singular: "evento", nuevo: "Nuevo",
      fields: [
        { key: "tipoEvento", label: "Tipo de evento", type: "text", required: true },
        { key: "cantidadInvitados", label: "Cantidad de invitados", type: "number", required: true, min: 1, step: 1 },
        { key: "costoEvento", label: "Costo del evento", type: "number", required: true, min: 0, step: "0.01", format: money }
      ]
    },
    Reservas: {
      label: "Reservas", singular: "reserva", nuevo: "Nueva",
      fields: [
        // refLabel = texto en la lista desplegable; refName = texto corto en la tabla. El valor enviado sigue siendo el id real.
        { key: "clienteId", label: "Cliente", type: "select", ref: "Clientes", refLabel: (c) => c.nombre, refName: (c) => c.nombre, required: true },
        { key: "salonId", label: "Salón", type: "select", ref: "Salones", refLabel: (s) => `${s.nombre} (capacidad ${s.capacidad})`, refName: (s) => s.nombre, required: true },
        { key: "eventoId", label: "Evento", type: "select", ref: "Eventos", refLabel: (e) => `${e.tipoEvento} (${e.cantidadInvitados} invitados)`, refName: (e) => e.tipoEvento, required: true },
        { key: "fechaReserva", label: "Fecha de reserva", type: "datetime", required: true, format: fmtDate },
        { key: "montoPagado", label: "Monto pagado", type: "number", required: true, min: 0, step: "0.01", format: money },
        { key: "estadoPago", label: "Estado de pago", type: "text", required: true, list: true, badge: true }
      ]
    }
  };

  const state = { current: "Salones", rows: [], refs: {}, editingId: null, loading: false };

  // ---------- Mensajes ----------
  function showError(err) {
    const box = $("alert");
    const list = (err.details || []).map((m) => `<li>${esc(m)}</li>`).join("");
    box.className = "alert error";
    box.innerHTML = `<strong>${esc(err.message || "Ocurrió un error inesperado.")}</strong>${list ? `<ul>${list}</ul>` : ""}`;
    box.hidden = false;
    box.scrollIntoView({ behavior: "smooth", block: "nearest" });
  }
  function showOk(msg) {
    const box = $("alert");
    box.className = "alert ok";
    box.textContent = msg;
    box.hidden = false;
  }
  const clearAlert = () => { $("alert").hidden = true; };

  function setLoading(on) {
    state.loading = on;
    $("loading").hidden = !on;
    $("refresh").disabled = on;
    document.querySelectorAll("#form button, #table button").forEach((b) => (b.disabled = on));
  }

  // ---------- Carga de datos ----------
  async function loadRefs(section) {
    const refs = SECTIONS[section].fields.filter((f) => f.type === "select").map((f) => f.ref);
    const unique = [...new Set(refs)];
    const results = await Promise.all(unique.map((r) => Api.list(r)));
    unique.forEach((r, i) => (state.refs[r] = results[i] || []));
  }

  async function loadSection(section) {
    clearAlert();
    state.current = section;
    state.editingId = null;
    renderNav();
    setLoading(true);
    try {
      await loadRefs(section);
      state.rows = (await Api.list(section)) || [];
    } catch (e) {
      state.rows = [];
      showError(e);
    } finally {
      renderForm();
      renderTable();
      setLoading(false);
    }
  }

  // ---------- Render ----------
  function renderNav() {
    $("nav").innerHTML = Object.entries(SECTIONS)
      .map(([k, s]) => `<button type="button" data-sec="${k}" class="${k === state.current ? "active" : ""}">${s.label}</button>`)
      .join("");
  }

  function renderForm() {
    const sec = SECTIONS[state.current];
    const editing = state.editingId != null;
    const row = editing ? state.rows.find((r) => r.id === state.editingId) || {} : {};
    $("form-title").textContent = editing ? `Editar ${sec.singular} #${state.editingId}` : `${sec.nuevo} ${sec.singular}`;

    const inputs = sec.fields.map((f) => {
      const val = row[f.key];
      const id = `f_${f.key}`;
      let control;
      if (f.type === "select") {
        const opts = (state.refs[f.ref] || [])
          .map((o) => `<option value="${o.id}" ${String(val) === String(o.id) ? "selected" : ""}>${esc(f.refLabel(o))}</option>`)
          .join("");
        control = `<select id="${id}" name="${f.key}" ${f.required ? "required" : ""}>
          <option value="">— Selecciona —</option>${opts}</select>`;
      } else if (f.type === "datetime") {
        control = `<input id="${id}" name="${f.key}" type="datetime-local" value="${isoToLocalInput(val)}" ${f.required ? "required" : ""}>`;
      } else {
        const attrs = [
          `type="${f.type}"`, `id="${id}"`, `name="${f.key}"`,
          f.required ? "required" : "",
          f.min != null ? `min="${f.min}"` : "",
          f.step != null ? `step="${f.step}"` : "",
          f.list ? `list="dl_${f.key}"` : "",
          `value="${esc(val ?? "")}"`
        ].join(" ");
        control = `<input ${attrs}>` + (f.list
          ? `<datalist id="dl_${f.key}">${window.APP_CONFIG.ESTADOS_PAGO.map((e) => `<option value="${esc(e)}">`).join("")}</datalist>`
          : "");
      }
      return `<label for="${id}">${f.label}${f.required ? " *" : ""}${control}</label>`;
    }).join("");

    const warn = sec.fields.some((f) => f.type === "select" && !(state.refs[f.ref] || []).length)
      ? `<p class="empty" style="grid-column:1/-1">Para crear una reserva primero debe existir al menos un cliente, un salón y un evento.</p>` : "";

    $("form").innerHTML = `${inputs}${warn}<div id="hint" class="hint" role="status" hidden></div>
      <div class="actions">
        <button class="btn" type="submit">${editing ? "Guardar cambios" : "Crear"}</button>
        ${editing ? `<button class="btn ghost" type="button" id="cancel">Cancelar</button>` : ""}
      </div>`;
  }

  function renderTable() {
    const sec = SECTIONS[state.current];
    const n = state.rows.length;
    $("page-title").textContent = sec.label;
    $("list-title").textContent = `${n} ${n === 1 ? "registro" : "registros"}`;
    if (!n) {
      $("table").innerHTML = `<tr><td class="empty">Aún no hay ${sec.label.toLowerCase()}. Completa el formulario de arriba para crear el primero.</td></tr>`;
      return;
    }
    const isNum = (f) => f.type === "number";
    const head = `<tr><th>ID</th>${sec.fields.map((f) => `<th class="${isNum(f) ? "num" : ""}">${f.label}</th>`).join("")}<th></th></tr>`;
    const body = state.rows.map((r) => {
      const cells = sec.fields.map((f) => {
        let v = r[f.key];
        if (f.type === "select") {
          const o = (state.refs[f.ref] || []).find((x) => x.id === v);
          return `<td>${esc(o ? f.refName(o) : "(eliminado)")}</td>`;
        }
        if (f.badge) {
          const cls = String(v ?? "").toLowerCase().replace(/[^a-z]/g, "");
          return `<td><span class="badge ${esc(cls)}">${esc(v)}</span></td>`;
        }
        return `<td class="${isNum(f) ? "num" : ""}">${esc(f.format ? f.format(v) : v)}</td>`;
      }).join("");
      return `<tr><td class="id">${r.id}</td>${cells}
        <td class="row-actions">
          <button class="btn ghost small" data-edit="${r.id}" type="button">Editar</button>
          <button class="btn danger small" data-del="${r.id}" type="button">Eliminar</button>
        </td></tr>`;
    }).join("");
    $("table").innerHTML = `<thead>${head}</thead><tbody>${body}</tbody>`;
  }

  // ---------- Validaciones de reserva (aviso previo; el servidor valida igual) ----------
  function validateReserva(dto) {
    const msgs = [];
    const salon = (state.refs.Salones || []).find((s) => s.id === dto.salonId);
    const evento = (state.refs.Eventos || []).find((e) => e.id === dto.eventoId);

    if (salon && evento && evento.cantidadInvitados > salon.capacidad) {
      msgs.push(
        `Capacidad: el evento "${evento.tipoEvento}" tiene ${evento.cantidadInvitados} invitados y el salón "${salon.nombre}" solo admite ${salon.capacidad} personas. Elige un salón con más capacidad o reduce los invitados del evento.`
      );
    }

    if (salon && dto.fechaReserva) {
      const dia = new Date(dto.fechaReserva).toDateString();
      const choque = state.rows.find(
        (r) => r.salonId === dto.salonId && r.id !== state.editingId && new Date(r.fechaReserva).toDateString() === dia
      );
      if (choque) {
        const fecha = new Date(dto.fechaReserva).toLocaleDateString("es-DO", { dateStyle: "long" });
        msgs.push(`Disponibilidad: el salón "${salon.nombre}" ya está reservado el ${fecha}. Elige otra fecha u otro salón.`);
      }
    }
    return msgs;
  }

  function updateHint() {
    const hint = $("hint");
    if (!hint || state.current !== "Reservas") return;
    const get = (k) => $("f_" + k).value;
    const dto = {
      salonId: get("salonId") ? Number(get("salonId")) : null,
      eventoId: get("eventoId") ? Number(get("eventoId")) : null,
      fechaReserva: localInputToIso(get("fechaReserva"))
    };
    const msgs = validateReserva(dto);
    hint.hidden = !msgs.length;
    hint.innerHTML = msgs.length ? `<strong>No se podrá guardar así:</strong><ul>${msgs.map((m) => `<li>${esc(m)}</li>`).join("")}</ul>` : "";
  }

  // ---------- Eventos ----------
  function readForm() {
    const sec = SECTIONS[state.current];
    const dto = {};
    for (const f of sec.fields) {
      const raw = $("f_" + f.key).value;
      if (f.type === "number" || f.type === "select") dto[f.key] = raw === "" ? null : Number(raw);
      else if (f.type === "datetime") dto[f.key] = localInputToIso(raw);
      else dto[f.key] = raw.trim();
    }
    return dto;
  }

  async function onSubmit(e) {
    e.preventDefault();
    clearAlert();
    if (!$("form").reportValidity()) return;
    const dto = readForm();
    if (state.current === "Reservas") {
      const problemas = validateReserva(dto);
      if (problemas.length) {
        showError({ message: "No se puede guardar la reserva.", details: problemas });
        return;
      }
    }
    const editing = state.editingId != null;
    setLoading(true);
    try {
      if (editing) {
        await Api.update(state.current, state.editingId, { id: state.editingId, ...dto });
      } else {
        await Api.create(state.current, dto);
      }
      state.editingId = null;
      state.rows = (await Api.list(state.current)) || [];
      showOk(editing ? "Cambios guardados correctamente." : "Registro creado correctamente.");
      renderForm();
      renderTable();
    } catch (err) {
      showError(err); // se conservan los datos escritos en el formulario
    } finally {
      setLoading(false);
    }
  }

  async function onTableClick(e) {
    const edit = e.target.closest("[data-edit]");
    const del = e.target.closest("[data-del]");
    if (edit) {
      state.editingId = Number(edit.dataset.edit);
      clearAlert();
      renderForm();
      window.scrollTo({ top: 0, behavior: "smooth" });
    } else if (del) {
      const id = Number(del.dataset.del);
      if (!confirm(`¿Eliminar el registro #${id}? Esta acción no se puede deshacer.`)) return;
      clearAlert();
      setLoading(true);
      try {
        await Api.remove(state.current, id);
        state.rows = (await Api.list(state.current)) || [];
        if (state.editingId === id) state.editingId = null;
        showOk("Registro eliminado.");
        renderForm();
        renderTable();
      } catch (err) {
        showError(err);
      } finally {
        setLoading(false);
      }
    }
  }

  document.addEventListener("DOMContentLoaded", () => {
    const marca = window.APP_CONFIG.NOMBRE_SALON || "Reservas";
    $("brand-name").textContent = marca;
    document.title = `${marca} · Reservas`;
    $("nav").addEventListener("click", (e) => {
      const b = e.target.closest("[data-sec]");
      if (b) loadSection(b.dataset.sec);
    });
    $("form").addEventListener("submit", onSubmit);
    $("form").addEventListener("change", updateHint);
    $("form").addEventListener("click", (e) => {
      if (e.target.id === "cancel") { state.editingId = null; clearAlert(); renderForm(); }
    });
    $("table").addEventListener("click", onTableClick);
    $("refresh").addEventListener("click", () => loadSection(state.current));
    loadSection(state.current);
  });
})();