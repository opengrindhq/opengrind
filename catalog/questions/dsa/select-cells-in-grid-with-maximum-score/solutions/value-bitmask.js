/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxScore(grid) {
    const rows = grid.length;
    // rowsWith[v] lists the rows that hold value v, for values up to 100.
    const rowsWith = Array.from({ length: 101 }, () => []);
    grid.forEach((row, r) => {
        for (const v of new Set(row)) {
            rowsWith[v].push(r);
        }
    });
    const full = 1 << rows;
    // best[mask] is the highest score using exactly the rows in mask, or -1 if none is possible.
    const best = new Array(full).fill(-1);
    best[0] = 0;
    for (let v = 1; v <= 100; v++) {
        if (rowsWith[v].length === 0) {
            continue;
        }
        const old = best.slice(); // the entries before v, so v is never added twice
        for (const r of rowsWith[v]) {
            const bit = 1 << r;
            for (let mask = 0; mask < full; mask++) {
                if ((mask & bit) || old[mask] < 0) {
                    continue;
                }
                const nxt = mask | bit;
                const before = best[nxt];
                const total = old[mask] + v;
                const kept = Math.max(before, total);
                best[nxt] = kept;
            }
        }
    }
    return Math.max(...best);
}
