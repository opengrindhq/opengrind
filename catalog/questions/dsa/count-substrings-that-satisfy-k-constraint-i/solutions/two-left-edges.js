/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function countKConstraintSubstrings(s, k) {
    const n = s.length;
    const zeros = new Array(n + 1).fill(0);
    const ones = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        zeros[i + 1] = zeros[i] + (s[i] === '0' ? 1 : 0);
        ones[i + 1] = ones[i] + (s[i] === '1' ? 1 : 0);
    }
    let total = 0;
    let firstZero = 0, firstOne = 0;
    for (let end = 0; end < n; end++) {
        while (zeros[end + 1] - zeros[firstZero] > k) {
            firstZero++;
        }
        while (ones[end + 1] - ones[firstOne] > k) {
            firstOne++;
        }
        const start = Math.min(firstZero, firstOne);  // one limit is enough, so the smaller edge decides
        const good = end - start + 1;
        total += good;
    }
    return total;
}
