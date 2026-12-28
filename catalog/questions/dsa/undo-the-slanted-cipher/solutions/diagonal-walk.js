/**
 * @param {string} encodedText
 * @param {number} rows
 * @return {string}
 */
function readSlanted(encodedText, rows) {
    const cols = Math.floor(encodedText.length / rows);
    const out = [];
    for (let start = 0; start < cols; start++) {
        let row = 0, col = start;
        while (row < rows && col < cols) {
            const position = row * cols + col;
            out.push(encodedText[position]);
            row++;
            col++;
        }
    }
    return out.join('').replace(/ +$/, '');
}
