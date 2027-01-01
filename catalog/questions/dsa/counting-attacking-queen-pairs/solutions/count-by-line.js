/**
 * @param {number} n
 * @param {number[]} rows
 * @param {number[]} cols
 * @return {number}
 */
function countAttackingPairs(n, rows, cols) {
    const rowCounts = new Map(), colCounts = new Map(), diagonalCounts = new Map(), antiCounts = new Map();
    const addOne = (counts, line) => counts.set(line, (counts.get(line) || 0) + 1);
    for (let i = 0; i < rows.length; i++) {
        const r = rows[i], c = cols[i];
        const diagonal = r - c, anti = r + c;
        addOne(rowCounts, r);
        addOne(colCounts, c);
        addOne(diagonalCounts, diagonal);
        addOne(antiCounts, anti);
    }
    const groups = [rowCounts, colCounts, diagonalCounts, antiCounts];
    let total = 0;
    for (let g = 0; g < groups.length; g++) {
        let pairs = 0;
        for (const k of groups[g].values()) pairs += k * (k - 1) / 2;
        total += pairs;
    }
    return total % 1000000007;
}
