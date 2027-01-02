function largestZeroSumSubmatrix(matrix) {
    const n = matrix.length, m = matrix[0].length;
    let best = 0;
    for (let top = 0; top < n; top++) {
        const columnSums = new Array(m).fill(0);
        for (let bottom = top; bottom < n; bottom++) {
            // columnSums[c] is the sum of column c from row top to row bottom.
            for (let c = 0; c < m; c++) columnSums[c] += matrix[bottom][c];
            const height = bottom - top + 1;
            for (let left = 0; left < m; left++) {
                let total = 0;
                let end = left - 1;  // the last column of the widest zero-sum run from left; none yet
                for (let right = left; right < m; right++) {
                    total += columnSums[right];
                    if (total === 0) end = right;
                }
                const width = end - left + 1;  // 0 when no run was found
                const area = height * width;
                best = Math.max(best, area);
            }
        }
    }
    return best;
}
