/**
 * @param {number} num
 * @return {boolean}
 */
function isPerfectSquare(num) {
    let i = 1;
    let square = i * i;
    while (square <= num) { // past num, every later square is bigger still
        if (square === num) return true;
        i++;
        square = i * i;
    }
    return false;
}
