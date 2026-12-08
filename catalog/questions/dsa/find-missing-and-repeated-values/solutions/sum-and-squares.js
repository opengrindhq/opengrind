/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function findMissingAndRepeatedValues(grid) {
    const size = grid.length * grid.length;
    let total = 0, squares = 0;
    for (const row of grid) {
        for (const value of row) {
            total += value;
            squares += value * value;
        }
    }
    const expectedTotal = size * (size + 1) / 2;
    const expectedSquares = size * (size + 1) * (2 * size + 1) / 6;
    const repeatedMinusMissing = total - expectedTotal;
    const repeatedPlusMissing = (squares - expectedSquares) / repeatedMinusMissing;
    const repeated = (repeatedMinusMissing + repeatedPlusMissing) / 2;
    const missing = repeated - repeatedMinusMissing;
    return [repeated, missing];
}
