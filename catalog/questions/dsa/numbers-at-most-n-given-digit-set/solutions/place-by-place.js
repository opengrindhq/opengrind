/**
 * @param {string[]} digits
 * @param {number} n
 * @return {number}
 */
function atMostNGivenDigitSet(digits, n) {
    const s = String(n);
    const m = digits.length;
    let total = 0;
    for (let length = 1; length < s.length; length++) {
        total += m ** length;
    }
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        let smaller = 0;
        let found = false;
        for (const d of digits) {
            if (d < ch) smaller++;
            if (d === ch) found = true;
        }
        total += smaller * m ** (s.length - i - 1);
        if (!found) return total;
    }
    return total + 1;
}
