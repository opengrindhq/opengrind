function matrixReshape(mat, r, c) {
    const m = mat.length, n = mat[0].length;
    if (m * n !== r * c) {
        return mat;
    }
    const result = Array.from({ length: r }, () => new Array(c).fill(0));
    for (let index = 0; index < m * n; index++) {
        const i = Math.floor(index / n), j = index % n;
        const row = Math.floor(index / c), col = index % c;
        const value = mat[i][j];
        result[row][col] = value;
    }
    return result;
}
