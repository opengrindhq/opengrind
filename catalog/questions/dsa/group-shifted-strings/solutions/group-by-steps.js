function groupShifted(strings) {
    const groups = new Map();
    for (const word of strings) {
        const base = word.charCodeAt(0);
        const key = [...word].map((ch) => (ch.charCodeAt(0) - base + 26) % 26).join(",");
        if (!groups.has(key)) groups.set(key, []);
        groups.get(key).push(word);
    }
    return [...groups.values()];
}
