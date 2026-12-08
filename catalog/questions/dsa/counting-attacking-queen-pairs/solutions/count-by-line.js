/**
 * @param {number} n
 * @param {number[]} rows
 * @param {number[]} cols
 * @return {number}
 */
function countAttackingPairs(n, rows, cols) {
    const byRow = new Map(), byCol = new Map(), byDiff = new Map(), bySum = new Map();
    const bump = (map, key) => map.set(key, (map.get(key) || 0) + 1);
    for (let i = 0; i < rows.length; i++) {
        bump(byRow, rows[i]);
        bump(byCol, cols[i]);
        bump(byDiff, rows[i] - cols[i]);
        bump(bySum, rows[i] + cols[i]);
    }
    let total = 0;
    for (const map of [byRow, byCol, byDiff, bySum]) {
        for (const k of map.values()) total += k * (k - 1) / 2;
    }
    return total % 1000000007;
}
