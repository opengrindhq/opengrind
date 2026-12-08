/**
 * @param {number} left
 * @param {number} right
 * @return {number[]}
 */
function selfDividingNumbers(left, right) {
    const result = [];
    for (let n = left; n <= right; n++) {
        let ok = true;
        for (let m = n; m > 0 && ok; m = Math.floor(m / 10)) {
            const d = m % 10;
            if (d === 0 || n % d !== 0) {
                ok = false;
            }
        }
        if (ok) {
            result.push(n);
        }
    }
    return result;
}
