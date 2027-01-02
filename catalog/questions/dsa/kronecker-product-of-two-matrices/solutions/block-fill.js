/**
 * @param {number[][]} a
 * @param {number[][]} b
 * @return {number[][]}
 */
function kroneckerProduct(a, b) {
    const n = a.length, m = a[0].length;
    const p = b.length, q = b[0].length;
    const c = Array.from({length: n * p}, () => new Array(m * q).fill(0));
    for (let i = 0; i < n; i++)
        for (let j = 0; j < m; j++) {
            // The block for a[i][j] starts below i blocks and to the right of j blocks.
            const top = i * p, left = j * q;
            for (let k = 0; k < p; k++)
                for (let l = 0; l < q; l++)
                    c[top + k][left + l] = a[i][j] * b[k][l];
        }
    return c;
}
