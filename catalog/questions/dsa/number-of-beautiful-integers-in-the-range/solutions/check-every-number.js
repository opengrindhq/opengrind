/**
 * @param {number} low
 * @param {number} high
 * @param {number} k
 * @return {number}
 */
function numberOfBeautifulIntegers(low, high, k) {
    let count = 0;
    for (let x = low; x <= high; x++) {
        if (x % k !== 0) continue;
        const digits = String(x);
        let even = 0;
        for (const ch of digits) {
            if (Number(ch) % 2 === 0) even++;
        }
        const odd = digits.length - even;
        if (even === odd) count++;
    }
    return count;
}
