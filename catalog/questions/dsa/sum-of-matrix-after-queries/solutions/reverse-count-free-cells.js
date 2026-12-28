/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number}
 */
function matrixSumQueries(n, queries) {
    const rowFixed = new Array(n).fill(false);
    const colFixed = new Array(n).fill(false);
    let rowsFixed = 0, colsFixed = 0;
    let total = 0;
    for (let q = queries.length - 1; q >= 0; q--) {
        const [kind, index, value] = queries[q];
        if (kind === 0) {
            if (!rowFixed[index]) {
                rowFixed[index] = true;
                rowsFixed++;
                const free = n - colsFixed;  // the rest of this row belongs to later column queries
                total += value * free;
            }
        } else if (!colFixed[index]) {
            colFixed[index] = true;
            colsFixed++;
            const free = n - rowsFixed;  // the rest of this column belongs to later row queries
            total += value * free;
        }
    }
    return total;
}
