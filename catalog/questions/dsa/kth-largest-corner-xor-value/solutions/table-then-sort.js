function kthLargestValue(matrix, k) {
    const n = matrix[0].length;
    let above = new Array(n + 1).fill(0);
    const values = new Int32Array(matrix.length * n);
    let at = 0;
    for (const row of matrix) {
        const here = new Array(n + 1).fill(0);
        for (let j = 1; j <= n; j++) {
            here[j] = above[j] ^ here[j - 1] ^ above[j - 1] ^ row[j - 1];
            values[at++] = here[j];
        }
        above = here;
    }
    values.sort();
    return values[values.length - k];
}
