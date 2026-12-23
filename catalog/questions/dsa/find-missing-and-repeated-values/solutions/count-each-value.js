/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function findMissingAndRepeatedValues(grid) {
    const size = grid.length * grid.length;
    const counts = new Array(size + 1).fill(0);  // counts[0] is never used
    for (const row of grid) {
        for (const value of row) counts[value]++;
    }
    let repeated = 0, missing = 0;
    for (let value = 1; value <= size; value++) {
        if (counts[value] === 2) {
            repeated = value;
        } else if (counts[value] === 0) {
            missing = value;
        }
    }
    return [repeated, missing];
}
