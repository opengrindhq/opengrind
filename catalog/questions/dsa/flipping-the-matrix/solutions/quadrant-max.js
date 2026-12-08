function maxTopLeftSum(matrix) {
    const size = matrix.length;
    const half = size / 2;
    let total = 0;
    for (let i = 0; i < half; i++) {
        for (let j = 0; j < half; j++) {
            total += Math.max(
                matrix[i][j],
                matrix[i][size - 1 - j],
                matrix[size - 1 - i][j],
                matrix[size - 1 - i][size - 1 - j]
            );
        }
    }
    return total;
}
