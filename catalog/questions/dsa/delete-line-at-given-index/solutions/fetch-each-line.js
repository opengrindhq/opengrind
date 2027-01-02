function deleteLine(text, index) {
    let total = 1;
    for (const c of text) {
        if (c === "\n") total++;
    }
    const kept = [];
    for (let number = 0; number < total; number++) {
        if (number === index) continue;
        // The text can't say where a line starts, so walk there from the top.
        let start = 0;
        for (let passed = 0; passed < number; passed++) {
            start = text.indexOf("\n", start) + 1;
        }
        let end = text.indexOf("\n", start);
        if (end === -1) end = text.length;
        const line = text.slice(start, end);
        kept.push(line);
    }
    return kept.join("\n");
}
