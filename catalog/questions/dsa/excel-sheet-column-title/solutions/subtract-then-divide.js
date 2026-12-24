/**
 * @param {number} columnNumber
 * @return {string}
 */
function convertToTitle(columnNumber) {
    const letters = [];
    let n = columnNumber;
    while (n > 0) {
        const earlier = n - 1;                    // the columns before column n
        const rows = Math.floor(earlier / 26);    // full rows of 26 among them
        const place = earlier % 26;               // where column n sits in its own row, 0 to 25
        const letter = String.fromCharCode(65 + place);
        letters.push(letter);
        n = rows;  // the letters in front are the name of this column
    }
    return letters.reverse().join('');
}
