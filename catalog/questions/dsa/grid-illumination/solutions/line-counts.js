function gridIllumination(n, lamps, queries) {
    const cellKey = (r, c) => `${r},${c}`;
    const lit = new Set();
    const rows = new Map();
    const cols = new Map();
    const diagonals = new Map();
    const anti = new Map();
    const bump = (counts, line, delta) => counts.set(line, (counts.get(line) || 0) + delta);
    const countOf = (counts, line) => counts.get(line) || 0;

    for (const [lampR, lampC] of lamps) {
        if (!lit.has(cellKey(lampR, lampC))) {  // a lamp listed twice is still one lamp
            lit.add(cellKey(lampR, lampC));
            bump(rows, lampR, 1);
            bump(cols, lampC, 1);
            bump(diagonals, lampR - lampC, 1);
            bump(anti, lampR + lampC, 1);
        }
    }
    const answer = [];
    for (const [r, c] of queries) {
        const diagonal = r - c, antiDiagonal = r + c;
        const inRow = countOf(rows, r), inCol = countOf(cols, c);  // lamps on, for each line through the cell
        const inDiagonal = countOf(diagonals, diagonal), inAnti = countOf(anti, antiDiagonal);
        const illuminated = inRow > 0 || inCol > 0 || inDiagonal > 0 || inAnti > 0;
        answer.push(illuminated ? 1 : 0);
        for (let dr = -1; dr <= 1; dr++) {
            for (let dc = -1; dc <= 1; dc++) {
                const lampR = r + dr, lampC = c + dc;
                const k = cellKey(lampR, lampC);
                if (lit.has(k)) {
                    lit.delete(k);
                    bump(rows, lampR, -1);
                    bump(cols, lampC, -1);
                    bump(diagonals, lampR - lampC, -1);
                    bump(anti, lampR + lampC, -1);
                }
            }
        }
    }
    return answer;
}
