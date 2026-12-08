function rotateMatrixRight(mat, k) {
    const m = mat[0].length;
    const s = k % m;
    return mat.map(row => {
        const out = [];
        for (let j = 0; j < m; j++)
            out.push(row[(j - s + m) % m]);
        return out;
    });
}
