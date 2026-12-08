function reorderSpaces(text) {
    const words = text.split(" ").filter((w) => w.length > 0);
    const spaces = text.length - words.join("").length;
    if (words.length === 1) return words[0] + " ".repeat(spaces);
    const gap = Math.floor(spaces / (words.length - 1));
    const leftover = spaces % (words.length - 1);
    return words.join(" ".repeat(gap)) + " ".repeat(leftover);
}
