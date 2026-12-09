function tenthLine(text) {
    let start = 0;
    for (let i = 0; i < 9; i++) {
        const newline = text.indexOf("\n", start);
        if (newline === -1) return "";
        start = newline + 1;
    }
    const end = text.indexOf("\n", start);
    return end === -1 ? text.slice(start) : text.slice(start, end);
}
