function findOccurrences(matrix, target) {
    const result = [];
    for (let r = 0; r < matrix.length; r++) {
        for (let c = 0; c < matrix[r].length; c++) {
            if (matrix[r][c] === target) {
                result.push([r, c]);
            }
        }
    }
    return result;
}
