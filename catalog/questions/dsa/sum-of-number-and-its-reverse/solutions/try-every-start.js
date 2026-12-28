/**
 * @param {number} num
 * @return {boolean}
 */
function sumOfNumberAndReverse(num) {
    for (let x = 0; x <= num; x++) {
        let reverse = 0;
        for (let y = x; y > 0; y = Math.floor(y / 10)) {
            reverse = reverse * 10 + (y % 10);
        }
        const total = x + reverse;
        if (total === num) return true;
    }
    return false;
}
