/**
 * @param {number} n
 * @param {number} k
 * @return {number[]}
 */
function numsSameConsecDiff(n, k) {
    const found = [];
    const first = 10 ** (n - 1);
    for (let value = first; value < first * 10; value++) {
        const digits = String(value);
        let fits = true;
        for (let i = 1; i < n && fits; i++) {
            fits = Math.abs(Number(digits[i]) - Number(digits[i - 1])) === k;
        }
        if (fits) found.push(value);
    }
    return found;
}
