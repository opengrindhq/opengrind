function longestDiverseString(a, b, c) {
    const counts = { a: a, b: b, c: c };
    let out = "";
    while (true) {
        const order = ["a", "b", "c"].sort((x, y) => counts[y] - counts[x]);
        let pick = null;
        for (const ch of order) {
            if (counts[ch] === 0) continue;
            const n = out.length;
            if (n >= 2 && out[n - 1] === ch && out[n - 2] === ch) continue;
            pick = ch;
            break;
        }
        if (pick === null) return out;
        out += pick;
        counts[pick] -= 1;
    }
}
