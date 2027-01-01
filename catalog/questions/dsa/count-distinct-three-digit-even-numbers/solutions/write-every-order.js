/**
 * @param {number[]} digits
 * @return {number}
 */
function totalNumbers(digits) {
    const n = digits.length;
    const found = new Set();
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            for (let k = 0; k < n; k++) {
                if (i === j || i === k || j === k) {
                    continue;  // each entry is used at most once
                }
                const first = digits[i], middle = digits[j], last = digits[k];
                const number = 100 * first + 10 * middle + last;
                if (first !== 0 && last % 2 === 0) {
                    found.add(number);  // a set keeps a repeated number once
                }
            }
        }
    }
    return found.size;
}
