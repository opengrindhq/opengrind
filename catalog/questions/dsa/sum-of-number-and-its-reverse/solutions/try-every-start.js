/**
 * @param {number} num
 * @return {boolean}
 */
function sumOfNumberAndReverse(num) {
    for (let x = 0; x <= num; x++) {
        let reversed = 0;
        for (let y = x; y > 0; y = Math.floor(y / 10)) {
            reversed = reversed * 10 + (y % 10);
        }
        if (x + reversed === num) return true;
    }
    return false;
}
