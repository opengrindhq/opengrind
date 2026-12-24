/**
 * @param {number} num
 * @return {boolean}
 */
function isPerfectSquare(num) {
    for (let i = 1; i <= num; i++) {
        const square = i * i;
        if (square === num) return true;
    }
    return false;
}
