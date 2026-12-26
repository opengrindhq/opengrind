/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {number[]}
 */
function kWeakestRows(mat, k) {
    const keys = mat.map((row, i) => {
        let guards = 0;
        for (const cell of row) guards += cell;
        return [guards, i]; // the guard count first, the row index for ties
    });
    const ranked = [...keys].sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const weakest = ranked.slice(0, k).map(([guards, i]) => i);
    return weakest;
}
