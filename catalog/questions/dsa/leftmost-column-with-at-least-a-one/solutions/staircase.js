function leftmostColumn(matrix) {
    const [rows, cols] = matrix.dimensions();
    let row = 0, col = cols - 1, best = -1;
    while (row < rows && col >= 0) {
        const cell = matrix.get(row, col);
        if (cell === 1) {
            best = col;  // this column has a one, so only columns further left can beat it
            col--;
        } else {
            row++;  // everything left of a zero is zero too, so this row is done
        }
    }
    return best;
}
