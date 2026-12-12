// ============================================================
// Servicio HTTP: único lugar que habla con la API.
// ============================================================
(function () {
  class ApiError extends Error {
    constructor(message, status, details) {
      super(message);
      this.status = status;        // 0 = fallo de red
      this.details = details || []; // lista de mensajes legibles
    }
  }

  // Convierte cualquier cuerpo de error 400 (ProblemDetails, ValidationProblem, texto, arreglo) en mensajes.
  function extractMessages(body) {
    if (!body) return [];
    if (typeof body === "string") return [body];
    if (Array.isArray(body)) return body.flatMap(extractMessages);
    const out = [];
    if (body.errors && typeof body.errors === "object") {
      for (const [campo, msgs] of Object.entries(body.errors)) {
        (Array.isArray(msgs) ? msgs : [msgs]).forEach((m) => out.push(`${campo}: ${m}`));
      }
    }
    for (const k of ["message", "mensaje", "detail", "error"]) {
      if (typeof body[k] === "string") out.push(body[k]);
    }
    if (!out.length && typeof body.title === "string") out.push(body.title);
    return out;
  }

  async function request(method, path, body) {
    const url = window.APP_CONFIG.API_BASE_URL.replace(/\/+$/, "") + path;
    let res;
    try {
      res = await fetch(url, {
        method,
        headers: { "Content-Type": "application/json", Accept: "application/json" },
        body: body === undefined ? undefined : JSON.stringify(body)
      });
    } catch (e) {
      throw new ApiError(
        "No se pudo conectar con la API. Verifica que el backend esté corriendo en " +
          window.APP_CONFIG.API_BASE_URL +
          " y que el navegador confíe en su certificado HTTPS (abre esa URL una vez en otra pestaña).",
        0
      );
    }

    const text = await res.text();
    let data = null;
    if (text) {
      try { data = JSON.parse(text); } catch { data = text; }
    }

    if (!res.ok) {
      const msgs = extractMessages(data);
      const base =
        res.status === 400 ? "La API rechazó la solicitud (400 Bad Request)."
        : res.status === 404 ? "No se encontró el recurso (404)."
        : res.status >= 500 ? `Error del servidor (${res.status}).`
        : `Error ${res.status} ${res.statusText}.`;
      throw new ApiError(base, res.status, msgs);
    }
    return data;
  }

  window.Api = {
    ApiError,
    list: (recurso) => request("GET", `/api/${recurso}`),
    create: (recurso, dto) => request("POST", `/api/${recurso}`, dto),
    update: (recurso, id, dto) => request("PUT", `/api/${recurso}/${id}`, dto),
    remove: (recurso, id) => request("DELETE", `/api/${recurso}/${id}`)
  };
})();
