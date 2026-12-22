"use strict";

const root = document.documentElement;
root.classList.add("js");

const dataElement = document.getElementById("page-data");
const data = dataElement ? JSON.parse(dataElement.textContent) : null;

/* ---------- Light and dark ---------- */
const themeButton = document.querySelector("[data-theme-toggle]");
if (themeButton) {
  themeButton.hidden = false;
  themeButton.addEventListener("click", () => {
    const dark = root.dataset.theme
      ? root.dataset.theme === "dark"
      : matchMedia("(prefers-color-scheme: dark)").matches;
    root.dataset.theme = dark ? "light" : "dark";
    try { localStorage.setItem("theme", root.dataset.theme); } catch { /* private window */ }
  });
}

/* ---------- Menu on small screens ---------- */
const menuButton = document.querySelector(".menu-button");
const menu = document.getElementById("menu");
if (menuButton && menu) {
  menuButton.hidden = false;
  const setMenu = open => {
    menu.classList.toggle("open", open);
    menuButton.setAttribute("aria-expanded", String(open));
  };
  menuButton.addEventListener("click", () => setMenu(!menu.classList.contains("open")));
  menu.addEventListener("click", e => { if (e.target.closest("a")) setMenu(false); });
  document.addEventListener("keydown", e => {
    if (e.key === "Escape" && menu.classList.contains("open")) {
      setMenu(false);
      menuButton.focus();
    }
  });
}

/* On small screens older jobs start folded; on wide screens everything is open. */
const small = matchMedia("(max-width: 800px)");
const foldJobs = () => document.querySelectorAll(".timeline details").forEach((job, i) => { job.open = !small.matches || i === 0; });
foldJobs();
small.addEventListener("change", foldJobs);

/* Changing language keeps the visitor at the same section. */
for (const link of document.querySelectorAll("[data-language]")) {
  link.addEventListener("click", () => {
    const line = innerHeight / 3;
    const current = [...document.querySelectorAll("main section[id]")]
      .filter(s => s.getBoundingClientRect().top <= line).pop();
    link.hash = current ? current.id : "";
  });
}

/* ---------- Radius search illustration ---------- */
const demo = document.querySelector("[data-demo]");
if (demo && data) {
  const unitsPerKm = 44;
  // Sample positions on the drawing, not real people or places.
  const places = [[318, 150], [262, 214], [352, 226], [228, 142], [392, 168], [300, 282], [190, 236], [416, 262],
    [334, 82], [142, 118], [478, 132], [118, 286], [506, 226], [420, 338], [204, 336], [62, 178], [548, 62], [86, 48], [566, 318]];
  const map = demo.querySelector("[data-map]");
  const zone = demo.querySelector("[data-zone]");
  const you = demo.querySelector("[data-you]");
  const slider = demo.querySelector("input");
  const layer = demo.querySelector("[data-places]");
  let centre = [300, 190];

  const dots = places.map(([x, y]) => {
    const dot = document.createElementNS("http://www.w3.org/2000/svg", "circle");
    dot.setAttribute("class", "place");
    dot.setAttribute("cx", x);
    dot.setAttribute("cy", y);
    dot.setAttribute("r", 10);
    layer.append(dot);
    return dot;
  });

  const draw = () => {
    const km = Number(slider.value);
    const radius = km * unitsPerKm;
    for (const circle of [zone, you]) {
      circle.setAttribute("cx", centre[0]);
      circle.setAttribute("cy", centre[1]);
    }
    zone.setAttribute("r", radius);
    let found = 0;
    places.forEach(([x, y], i) => {
      const inside = Math.hypot(x - centre[0], y - centre[1]) <= radius;
      dots[i].classList.toggle("in", inside);
      if (inside) found++;
    });
    const radiusText = `${km} ${data.unit}`;
    slider.setAttribute("aria-valuetext", radiusText);
    demo.querySelector("[data-radius-text]").textContent = radiusText;
    demo.querySelector("[data-metres]").textContent = km * 1000;
    demo.querySelector("[data-result]").textContent = data.result.replace("{0}", found).replace("{1}", places.length);
  };

  slider.addEventListener("input", draw);
  map.addEventListener("click", e => {
    const box = map.getBoundingClientRect();
    centre = [(e.clientX - box.left) / box.width * 600, (e.clientY - box.top) / box.height * 380];
    draw();
  });
  draw();
}

/* ---------- Request form ---------- */
const form = document.querySelector("[data-request]");
if (form && data) {
  const text = data.messages;
  const status = form.querySelector("[data-status]");
  const buttons = form.querySelectorAll("button");
  const fields = [...form.querySelectorAll(".field input, .field select, .field textarea")];

  for (const link of document.querySelectorAll("[data-service]")) {
    link.addEventListener("click", () => {
      form.elements.service.value = link.dataset.service;
      if (form.elements.service.hasAttribute("aria-invalid")) check(form.elements.service);
    });
  }

  const problemWith = field => {
    const value = field.value.trim();
    if (!value) return field.required ? text.required : "";
    if (field.type === "email" && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) return text.invalidEmail;
    // Accept Arabic-Indic digits as well as 0-9.
    if (field.type === "tel" && (value.match(/\p{Nd}/gu) ?? []).length < 8) return text.invalidPhone;
    if (field.minLength > 0 && value.length < field.minLength) return text.detailsTooShort;
    return "";
  };

  const check = field => {
    const problem = problemWith(field);
    const id = field.id + "-error";
    let message = document.getElementById(id);
    if (problem && !message) {
      message = document.createElement("p");
      message.id = id;
      message.className = "error";
      field.after(message);
    }
    if (message) {
      if (problem) message.textContent = problem; else message.remove();
    }
    if (problem) field.setAttribute("aria-invalid", "true"); else field.removeAttribute("aria-invalid");
    const described = [field.dataset.hint, problem && id].filter(Boolean).join(" ");
    if (described) field.setAttribute("aria-describedby", described); else field.removeAttribute("aria-describedby");
    return !problem;
  };

  for (const field of fields) {
    field.addEventListener("input", () => { if (field.hasAttribute("aria-invalid")) check(field); });
  }

  const say = (message, bad = false) => {
    status.textContent = message;
    status.classList.toggle("bad", bad);
  };

  const summary = () => fields
    .filter(f => f.value.trim())
    .map(f => `${form.querySelector(`label[for="${f.id}"]`).firstChild.textContent.trim().replace(/[?؟]$/, "")}: ${f.value.trim()}`)
    .join("\n");

  const send = async () => {
    const controller = new AbortController();
    const timer = setTimeout(() => controller.abort(), 20000);
    buttons.forEach(b => { b.disabled = true; });
    say(text.sending);
    try {
      const body = Object.fromEntries(new FormData(form));
      body.access_key = data.accessKey;
      body.subject = `${text.subject}: ${form.elements.service.value}`;
      body.from_name = form.elements.name.value;
      const response = await fetch(form.action, {
        method: "POST",
        headers: { "Content-Type": "application/json", Accept: "application/json" },
        body: JSON.stringify(body),
        signal: controller.signal,
      });
      const answer = await response.json();
      if (!response.ok || !answer.success) throw new Error(answer.message);
      form.reset();
      say(text.sent);
    } catch {
      say(text.failed, true);
    } finally {
      clearTimeout(timer);
      buttons.forEach(b => { b.disabled = false; });
    }
  };

  form.addEventListener("submit", event => {
    event.preventDefault();
    const wrong = fields.filter(f => !check(f));
    if (wrong.length) {
      say("");
      wrong[0].focus();
      return;
    }
    if (form.elements.botcheck.checked) return;

    const subject = `${text.subject}: ${form.elements.service.value}`;
    const byWhatsApp = event.submitter ? event.submitter.value === "whatsapp" : !(data.accessKey || data.email);
    if (byWhatsApp) {
      open(`${data.whatsApp}?text=${encodeURIComponent(`${subject}\n\n${summary()}`)}`, "_blank", "noopener");
      say(text.openedWhatsApp);
    } else if (data.accessKey) {
      send();
    } else {
      location.href = `mailto:${data.email}?subject=${encodeURIComponent(subject)}&body=${encodeURIComponent(summary())}`;
      say(text.openedEmail);
    }
  });
}
