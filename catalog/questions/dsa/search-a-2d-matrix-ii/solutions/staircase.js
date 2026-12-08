function searchMatrix(matrix, target) {
    let row = 0, col = matrix[0].length - 1;
    while (row < matrix.length && col >= 0) {
        const value = matrix[row][col];
        if (value === target) return true;
        if (value > target) col--;
        else row++;
    }
    return false;
}
