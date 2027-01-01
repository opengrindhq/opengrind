/**
 * @param {string} s1
 * @param {string} s2
 * @param {number} x
 * @return {number}
 */
function minOperations(s1, s2, x) {
    const diffs = [];
    for (let i = 0; i < s1.length; i++) {
        if (s1[i] !== s2[i]) diffs.push(i);
    }
    const k = diffs.length;
    if (k % 2 === 1) return -1;
    const pairs = k / 2;
    const bill = pairs * x;  // every pair cleared by a flip costing x
    // saving[j]: the most taken off the bill using only the first j differences.
    const saving = new Array(k + 1).fill(0);
    for (let j = 2; j <= k; j++) {
        const left = diffs[j - 2];
        const right = diffs[j - 1];
        const gap = right - left;
        const refund = Math.max(0, x - gap);
        const joined = saving[j - 2] + refund;
        const skipped = saving[j - 1];
        const most = Math.max(skipped, joined);
        saving[j] = most;
    }
    return bill - saving[k];
}
