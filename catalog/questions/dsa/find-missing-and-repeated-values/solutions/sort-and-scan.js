/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function findMissingAndRepeatedValues(grid) {
    const values = grid.flat().sort((a, b) => a - b);
    let repeated = 0, missing = 0;
    let expected = 1;  // the smallest number not yet accounted for
    for (let i = 0; i < values.length; i++) {
        const value = values[i];
        if (value === expected) {
            expected++;
        } else if (value === expected - 1) {  // the number just met, again
            repeated = value;
        } else {  // the values jumped past expected, so it never comes
            missing = expected;
            expected = value + 1;
        }
    }
    if (missing === 0) missing = expected;  // nothing was skipped, so the largest number is missing
    return [repeated, missing];
}
