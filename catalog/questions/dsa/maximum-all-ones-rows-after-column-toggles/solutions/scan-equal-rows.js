/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function maxFullRows(matrix, k) {
    let best = 0;
    for (const row of matrix) {
        const zeros = row.filter(cell => cell === 0).length;
        if (zeros <= k && (k - zeros) % 2 === 0) {
            let same = 0;
            for (const other of matrix) {
                if (other.every((cell, c) => cell === row[c])) same++;
            }
            best = Math.max(best, same);
        }
    }
    return best;
}
