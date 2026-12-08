function gridIllumination(n, lamps, queries) {
    const cellKey = (r, c) => `${r},${c}`;
    const lit = new Set();
    const rows = new Map();
    const cols = new Map();
    const diagonals = new Map();
    const anti = new Map();
    const bump = (counts, line, delta) => counts.set(line, (counts.get(line) || 0) + delta);
    const countOf = (counts, line) => counts.get(line) || 0;

    for (const [r, c] of lamps) {
        if (!lit.has(cellKey(r, c))) {  // a lamp listed twice is still one lamp
            lit.add(cellKey(r, c));
            bump(rows, r, 1);
            bump(cols, c, 1);
            bump(diagonals, r - c, 1);
            bump(anti, r + c, 1);
        }
    }
    const answer = [];
    for (const [r, c] of queries) {
        const illuminated = countOf(rows, r) > 0 || countOf(cols, c) > 0
            || countOf(diagonals, r - c) > 0 || countOf(anti, r + c) > 0;
        answer.push(illuminated ? 1 : 0);
        for (let dr = -1; dr <= 1; dr++) {
            for (let dc = -1; dc <= 1; dc++) {
                const nr = r + dr, nc = c + dc;
                const k = cellKey(nr, nc);
                if (lit.has(k)) {
                    lit.delete(k);
                    bump(rows, nr, -1);
                    bump(cols, nc, -1);
                    bump(diagonals, nr - nc, -1);
                    bump(anti, nr + nc, -1);
                }
            }
        }
    }
    return answer;
}
