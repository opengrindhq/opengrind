function reorderSpaces(text) {
    const words = text.split(" ").filter((w) => w.length > 0);
    const spaces = text.length - words.join("").length;
    // One word has no gaps, so every space is a leftover.
    if (words.length === 1) return words[0] + " ".repeat(spaces);
    const gaps = words.length - 1;
    const each = Math.floor(spaces / gaps);
    const leftover = spaces % gaps;
    let line = words[0];
    for (let i = 1; i < words.length; i++) {
        line += " ".repeat(each) + words[i];
    }
    line += " ".repeat(leftover);
    return line;
}
