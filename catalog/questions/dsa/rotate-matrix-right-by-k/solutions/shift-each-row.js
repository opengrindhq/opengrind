function rotateMatrixRight(mat, k) {
    const n = mat.length, m = mat[0].length;
    const s = k % m;
    const out = Array.from({ length: n }, () => new Array(m));
    for (let j = 0; j < m; j++) {
        const target = j + s;
        const place = target % m;
        for (let i = 0; i < n; i++)
            out[i][place] = mat[i][j];
    }
    return out;
}
