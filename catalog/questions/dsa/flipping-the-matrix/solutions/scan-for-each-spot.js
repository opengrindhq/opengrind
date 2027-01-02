function maxTopLeftSum(matrix) {
    const size = matrix.length;
    const half = Math.floor(size / 2);
    let total = 0;
    for (let i = 0; i < half; i++) {
        for (let j = 0; j < half; j++) {
            const farRow = size - 1 - i;
            const farCol = size - 1 - j;
            let best = matrix[i][j];
            for (let row = 0; row < size; row++) {
                for (let col = 0; col < size; col++) {
                    const rowFits = row === i || row === farRow;
                    const colFits = col === j || col === farCol;
                    if (rowFits && colFits) {
                        best = Math.max(best, matrix[row][col]);
                    }
                }
            }
            total += best;
        }
    }
    return total;
}
