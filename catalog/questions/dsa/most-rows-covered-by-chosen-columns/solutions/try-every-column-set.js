/**
 * @param {number[][]} matrix
 * @param {number} numSelect
 * @return {number}
 */
function maxCoveredRows(matrix, numSelect) {
    const cols = matrix[0].length;
    const rowMasks = matrix.map((row) => {
        let mask = 0;
        for (let j = 0; j < cols; j++) {
            if (row[j] === 1) mask |= 1 << j;
        }
        return mask;
    });
    let best = 0;
    for (let chosen = 0; chosen < (1 << cols); chosen++) {
        let size = 0;
        for (let c = chosen; c !== 0; c &= c - 1) size++;
        if (size !== numSelect) continue;
        let covered = 0;
        for (const mask of rowMasks) {
            const outside = mask & ~chosen; // the row's 1-columns that weren't picked
            if (outside === 0) covered++;
        }
        best = Math.max(best, covered);
    }
    return best;
}
