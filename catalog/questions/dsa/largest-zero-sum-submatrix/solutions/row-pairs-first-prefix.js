function largestZeroSumSubmatrix(matrix) {
    const n = matrix.length, m = matrix[0].length;
    let best = 0;
    for (let top = 0; top < n; top++) {
        const columnSums = new Array(m).fill(0);
        for (let bottom = top; bottom < n; bottom++) {
            for (let c = 0; c < m; c++) columnSums[c] += matrix[bottom][c];
            const height = bottom - top + 1;
            const firstSeen = new Map([[0, 0]]);
            let total = 0;
            for (let j = 0; j < m; j++) {
                total += columnSums[j];
                if (firstSeen.has(total)) {
                    best = Math.max(best, height * (j + 1 - firstSeen.get(total)));
                } else {
                    firstSeen.set(total, j + 1);
                }
            }
        }
    }
    return best;
}
