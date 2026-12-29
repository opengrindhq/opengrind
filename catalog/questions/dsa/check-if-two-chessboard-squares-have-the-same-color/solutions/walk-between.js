/**
 * @param {string} coordinate1
 * @param {string} coordinate2
 * @return {boolean}
 */
function checkTwoChessboards(coordinate1, coordinate2) {
    let column = coordinate1.charCodeAt(0) - 97 + 1;
    let row = Number(coordinate1[1]);
    const endColumn = coordinate2.charCodeAt(0) - 97 + 1;
    const endRow = Number(coordinate2[1]);
    let same = true;
    while (column !== endColumn || row !== endRow) {
        if (column !== endColumn) {
            column += column < endColumn ? 1 : -1;
        } else {
            row += row < endRow ? 1 : -1;
        }
        same = !same; // squares that share a side never share a color
    }
    return same;
}
