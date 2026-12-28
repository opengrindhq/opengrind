/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxScore(grid) {
    const choices = grid.map((row) => [...new Set(row)]); // each row's different values
    const used = new Set();

    // The best final sum when the rows before r have added up to total.
    function pick(r, total) {
        if (r === grid.length) return total;
        let best = -1;
        for (const v of choices[r]) {
            if (!used.has(v)) {
                used.add(v);
                best = Math.max(best, pick(r + 1, total + v));
                used.delete(v);
            }
        }
        if (best < 0) { // every value of this row is taken, so the row gives nothing
            best = pick(r + 1, total);
        }
        return best;
    }

    return pick(0, 0);
}
