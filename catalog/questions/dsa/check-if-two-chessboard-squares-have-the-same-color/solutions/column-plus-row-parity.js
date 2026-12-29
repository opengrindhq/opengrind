/**
 * @param {string} coordinate1
 * @param {string} coordinate2
 * @return {boolean}
 */
function checkTwoChessboards(coordinate1, coordinate2) {
    const shade = (square) => {
        const column = square.charCodeAt(0) - 97 + 1;
        const row = Number(square[1]);
        const total = column + row;
        const remainder = total % 2;
        return remainder;
    };
    return shade(coordinate1) === shade(coordinate2);
}
