function longestDiverseString(a, b, c) {
    const counts = { a: a, b: b, c: c };
    const out = [];
    while (true) {
        const n = out.length;
        // Two equal letters at the end block that letter for this step.
        const blocked = n >= 2 && out[n - 1] === out[n - 2] ? out[n - 1] : "";
        let pick = "";
        for (const ch of ["a", "b", "c"].sort((x, y) => counts[y] - counts[x])) {
            if (counts[ch] > 0 && ch !== blocked) {
                pick = ch; // the biggest pile that may be used
                break;
            }
        }
        if (pick === "") return out.join("");
        out.push(pick);
        counts[pick] -= 1;
    }
}
