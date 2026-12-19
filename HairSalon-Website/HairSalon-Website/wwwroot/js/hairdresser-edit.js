document.addEventListener("change", event => {
    const input = event.target;
    if (!(input instanceof HTMLInputElement) || input.type !== "file" || !input.form) return;

    const preview = input.form.querySelector(`[data-hairdresser-preview="${CSS.escape(input.name)}"]`);
    if (!preview) return;

    const image = preview.querySelector("img");
    if (image.src.startsWith("blob:")) URL.revokeObjectURL(image.src);

    const file = input.files[0];
    if (!file || !file.type.startsWith("image/")) {
        image.removeAttribute("src");
        preview.hidden = true;
        return;
    }

    image.src = URL.createObjectURL(file);
    preview.hidden = false;
});
