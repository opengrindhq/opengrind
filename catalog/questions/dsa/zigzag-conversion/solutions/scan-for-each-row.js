/**
 * @param {string} s
 * @param {number} numRows
 * @return {string}
 */
function convert(s, numRows) {
    if (numRows === 1) {
        return s;
    }
    const bottom = numRows - 1;
    const period = 2 * bottom;  // letters in one trip down and back up
    const rowOf = [];
    for (let i = 0; i < s.length; i++) {
        const k = i % period;  // the letter's place in its trip
        const row = k <= bottom ? k : period - k;
        rowOf.push(row);
    }
    const result = [];
    for (let r = 0; r < numRows; r++) {
        for (let i = 0; i < s.length; i++) {
            if (rowOf[i] === r) {
                result.push(s[i]);
            }
        }
    }
    return result.join("");
}
