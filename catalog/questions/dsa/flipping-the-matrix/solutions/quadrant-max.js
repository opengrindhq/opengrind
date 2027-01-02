function maxTopLeftSum(matrix) {
    const size = matrix.length;
    const half = Math.floor(size / 2);
    let total = 0;
    for (let i = 0; i < half; i++) {
        for (let j = 0; j < half; j++) {
            const farRow = size - 1 - i;
            const farCol = size - 1 - j;
            const best = Math.max(
                matrix[i][j],
                matrix[i][farCol],
                matrix[farRow][j],
                matrix[farRow][farCol]
            );
            total += best;
        }
    }
    return total;
}
