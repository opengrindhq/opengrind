/**
 * @param {string} s
 * @return {number}
 */
function minimumCost(s) {
    const n = s.length;
    let total = 0;
    for (let i = 0; i + 1 < n; i++) {
        if (s[i] !== s[i + 1]) total += Math.min(i + 1, n - i - 1);
    }
    return total;
}
