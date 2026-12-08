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
    const saving = new Array(k + 1).fill(0);
    for (let j = 2; j <= k; j++) {
        const gain = x - (diffs[j - 1] - diffs[j - 2]);
        saving[j] = Math.max(saving[j - 1], saving[j - 2] + Math.max(0, gain));
    }
    return (k / 2) * x - saving[k];
}
