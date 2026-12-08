/**
 * @param {string} encodedText
 * @param {number} rows
 * @return {string}
 */
function readSlanted(encodedText, rows) {
    const cols = Math.floor(encodedText.length / rows);
    const parts = [];
    for (let start = 0; start < cols; start++) {
        let r = 0, c = start;
        while (r < rows && c < cols) {
            parts.push(encodedText[r * cols + c]);
            r++;
            c++;
        }
    }
    return parts.join('').replace(/ +$/, '');
}
