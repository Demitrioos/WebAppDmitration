// Проверка выполняется локально. Введённый ключ не отправляется на сервер
document.addEventListener("click", event => {
    const button = event.target.closest("[data-fill]");
    if (!button) return;
    const form = button.form;
    form.querySelector("input").value = form.querySelector("code").textContent;
    form.querySelector("output").replaceChildren();
});

document.addEventListener("input", event => {
    const form = event.target.closest(".check");
    if (form) form.querySelector("output").replaceChildren();
});

document.addEventListener("submit", async event => {
    const form = event.target;
    if (!form.matches(".check")) return;
    event.preventDefault();

    const input = form.querySelector("input");
    const output = form.querySelector("output");
    const hex = input.value.trim();
    output.className = "";
    if (!/^[0-9a-f]{64}$/i.test(hex)) {
        output.textContent = "Введи 64 символа ключа от 0 до 9 и от A до F.";
        return;
    }
    if (!window.crypto?.subtle) {
        output.textContent = "Для проверки открой игру по HTTPS или на localhost.";
        return;
    }

    try {
        const bytes = Uint8Array.from(hex.match(/../g), pair => parseInt(pair, 16));
        const key = await crypto.subtle.importKey("raw", bytes,
            {name: "HMAC", hash: "SHA-256"}, false, ["sign"]);
        const message = new TextEncoder().encode(form.dataset.name);
        const result = await crypto.subtle.sign("HMAC", key, message);
        if (input.value.trim() !== hex) return;
        const hash = Array.from(new Uint8Array(result),
            b => b.toString(16).padStart(2, "0")).join("").toUpperCase();
        const match = hash === form.dataset.tag;
        const code = document.createElement("code");
        code.textContent = hash;
        output.className = match ? "ok" : "wrong";
        output.replaceChildren(match ? "HMAC совпадает" : "HMAC не совпадает", code);
    } catch {
        output.textContent = "Браузеру не удалось выполнить проверку.";
    }
});
