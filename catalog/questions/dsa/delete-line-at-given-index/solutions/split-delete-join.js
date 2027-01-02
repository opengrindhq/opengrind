function deleteLine(text, index) {
    const lines = text.split("\n");
    const kept = [];
    for (let number = 0; number < lines.length; number++) {
        if (number !== index) kept.push(lines[number]);
    }
    return kept.join("\n");
}
