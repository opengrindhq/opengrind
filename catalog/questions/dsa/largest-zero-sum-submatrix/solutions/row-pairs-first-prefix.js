function largestZeroSumSubmatrix(matrix) {
    const n = matrix.length, m = matrix[0].length;
    let best = 0;
    for (let top = 0; top < n; top++) {
        const columnSums = new Array(m).fill(0);
        for (let bottom = top; bottom < n; bottom++) {
            for (let c = 0; c < m; c++) columnSums[c] += matrix[bottom][c];
            const height = bottom - top + 1;
            // Running total -> how many columns were added when it first came up.
            const firstSeen = new Map([[0, 0]]);
            let total = 0;
            for (let right = 0; right < m; right++) {
                total += columnSums[right];
                const added = right + 1;
                if (!firstSeen.has(total)) firstSeen.set(total, added);
                const first = firstSeen.get(total);
                const width = added - first;  // 0 when the total is new
                const area = height * width;
                best = Math.max(best, area);
            }
        }
    }
    return best;
}
