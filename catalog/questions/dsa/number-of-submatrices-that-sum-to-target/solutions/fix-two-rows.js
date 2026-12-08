/**
 * @param {number[][]} matrix
 * @param {number} target
 * @return {number}
 */
function numSubmatrixSumTarget(matrix, target) {
    const rows = matrix.length, cols = matrix[0].length;
    let count = 0;
    for (let top = 0; top < rows; top++) {
        const columnSums = new Array(cols).fill(0);
        for (let bottom = top; bottom < rows; bottom++) {
            for (let c = 0; c < cols; c++) columnSums[c] += matrix[bottom][c];
            const seen = new Map([[0, 1]]);
            let running = 0;
            for (const total of columnSums) {
                running += total;
                count += seen.get(running - target) || 0;
                seen.set(running, (seen.get(running) || 0) + 1);
            }
        }
    }
    return count;
}
