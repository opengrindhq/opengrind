/**
 * @param {number} n
 * @return {string[]}
 */
function snakeGrid(n) {
    const rows = [];
    for (let r = 0; r < n; r++) {
        const start = r * n + 1;
        const vals = [];
        for (let k = 0; k < n; k++) {
            vals.push(r % 2 === 0 ? start + k : start + (n - 1 - k));
        }
        rows.push(vals.join(' '));
    }
    return rows;
}
