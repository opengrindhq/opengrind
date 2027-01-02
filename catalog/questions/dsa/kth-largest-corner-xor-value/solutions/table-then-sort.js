function kthLargestValue(matrix, k) {
    const n = matrix[0].length;
    let above = new Array(n + 1).fill(0);
    const values = new Int32Array(matrix.length * n);
    let at = 0;
    for (const row of matrix) {
        const here = new Array(n + 1).fill(0);
        for (let j = 1; j <= n; j++) {
            const up = above[j];
            const left = here[j - 1];
            const shared = above[j - 1]; // the block inside both rectangles
            const cell = row[j - 1];
            // up ^ left cancels the shared block, so XOR it back in once.
            here[j] = up ^ left ^ shared ^ cell;
            values[at++] = here[j];
        }
        above = here;
    }
    values.sort();
    return values[values.length - k];
}
