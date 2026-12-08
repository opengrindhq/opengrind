function deleteLine(text, index) {
    const lines = text.split("\n");
    lines.splice(index, 1);
    return lines.join("\n");
}
