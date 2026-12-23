/**
 * @param {number} k
 * @param {number} n
 * @return {number[][]}
 */
function combinationSum3(k, n) {
    const result = [];
    // Every set of k digits in increasing order, starting with 1, 2, ..., k.
    const digits = Array.from({ length: k }, (_, i) => i + 1);
    while (true) {
        let total = 0;
        for (const digit of digits) total += digit;
        if (total === n) result.push(digits.slice());
        // The next set: raise the last digit that can still go up, and restart the ones after it.
        let last = k - 1;
        while (last >= 0 && digits[last] === 10 - k + last) last--;
        if (last < 0) return result;
        digits[last]++;
        for (let i = last + 1; i < k; i++) digits[i] = digits[i - 1] + 1;
    }
}
