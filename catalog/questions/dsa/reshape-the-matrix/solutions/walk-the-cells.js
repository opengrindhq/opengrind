function matrixReshape(mat, r, c) {
    const m = mat.length, n = mat[0].length;
    if (m * n !== r * c) {
        return mat;
    }
    const result = Array.from({ length: r }, () => new Array(c).fill(0));
    for (let index = 0; index < m * n; index++) {
        result[Math.floor(index / c)][index % c] = mat[Math.floor(index / n)][index % n];
    }
    return result;
}
