/**
 * @param {string} coordinate1
 * @param {string} coordinate2
 * @return {boolean}
 */
function checkTwoChessboards(coordinate1, coordinate2) {
    const shade = (square) => (square.charCodeAt(0) - 97 + 1 + Number(square[1])) % 2;
    return shade(coordinate1) === shade(coordinate2);
}
