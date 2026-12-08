/**
 * @param {number} num
 * @return {boolean}
 */
function isPerfectSquare(num) {
    let low = 1, high = num;
    while (low <= high) {
        const mid = Math.floor((low + high) / 2);
        const square = mid * mid;
        if (square === num) return true;
        if (square < num) {
            low = mid + 1;
        } else {
            high = mid - 1;
        }
    }
    return false;
}
