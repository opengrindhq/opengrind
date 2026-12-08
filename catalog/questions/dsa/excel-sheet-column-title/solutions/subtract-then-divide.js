/**
 * @param {number} columnNumber
 * @return {string}
 */
function convertToTitle(columnNumber) {
    let n = columnNumber;
    const letters = [];
    while (n > 0) {
        n -= 1;
        letters.push(String.fromCharCode(65 + (n % 26)));
        n = Math.floor(n / 26);
    }
    return letters.reverse().join('');
}
