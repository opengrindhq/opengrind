/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function largestPalindrome(n, k) {
    const half = Math.floor(n / 2);
    // The free digits: the first half, and the middle digit when n is odd.
    const digits = new Array(n - half).fill(9);
    while (digits[0] > 0) { // no leading zero
        const head = digits.join("");
        const number = head + head.slice(0, half).split("").reverse().join("");
        let rest = 0;
        for (const ch of number) rest = (rest * 10 + Number(ch)) % k;
        if (rest === 0) return number;
        // Count the free digits down by one.
        let i = digits.length - 1;
        while (digits[i] === 0) {
            digits[i] = 9;
            i--;
        }
        digits[i]--;
    }
    return "";
}
