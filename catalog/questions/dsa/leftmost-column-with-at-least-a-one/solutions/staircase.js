function leftmostColumn(matrix) {
    const [rows, cols] = matrix.dimensions();
    let row = 0;
    let col = cols - 1;
    let best = -1;
    while (row < rows && col >= 0) {
        if (matrix.get(row, col) === 1) {
            best = col;
            col--;
        } else {
            row++;
        }
    }
    return best;
}
