function tenthLine(text) {
    const lines = text.split("\n");
    return lines.length > 9 ? lines[9] : "";
}
