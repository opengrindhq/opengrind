/**
 * @param {string} s
 * @return {number}
 */
function countBinarySubstrings(s) {
    const n = s.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 2; j <= n; j += 2) {
            const half = Math.floor((j - i) / 2);
            const sub = s.slice(i, j);
            if (sub === "0".repeat(half) + "1".repeat(half) || sub === "1".repeat(half) + "0".repeat(half)) {
                total++;
            }
        }
    }
    return total;
}
