/**
 * @param {number} n
 * @param {number[]} rows
 * @param {number[]} cols
 * @return {number}
 */
function countAttackingPairs(n, rows, cols) {
    let total = 0;
    const m = rows.length;
    for (let i = 0; i < m - 1; i++) {
        for (let j = i + 1; j < m; j++) {
            const down = Math.abs(rows[i] - rows[j]);
            const across = Math.abs(cols[i] - cols[j]);
            if (down === 0 || across === 0 || down === across) total++;
        }
    }
    return total % 1000000007;
}
