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
            if (d === 0) {
                ok = false;  // nothing can be divided by zero
            } else {
                const r = n % d;  // divide all of n, not what is left in m
                if (r !== 0) {
                    ok = false;
                }
            }
        }
        if (ok) {
            result.push(n);
        }
    }
    return result;
}
