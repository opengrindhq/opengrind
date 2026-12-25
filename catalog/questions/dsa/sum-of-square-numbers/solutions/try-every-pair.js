/**
 * @param {number} c
 * @return {boolean}
 */
function judgeSquareSum(c) {
    let a = 0;
    while (a * a <= c) {
        let b = 0;
        while (b * b <= c) {
            const total = a * a + b * b;
            if (total === c) return true;
            b++;
        }
        a++;
    }
    return false;
}
