/**
 * @param {number[]} rolls
 * @param {number} mean
 * @param {number} n
 * @return {number[]}
 */
function missingRolls(rolls, mean, n) {
    const known = rolls.reduce((a, b) => a + b, 0);
    // The lost rolls must total this much for every roll together to average to mean.
    const needed = mean * (rolls.length + n) - known;
    if (needed < n || needed > 6 * n) return [];
    const base = Math.floor(needed / n), extra = needed % n;
    const result = [];
    for (let i = 0; i < n; i++) result.push(i < extra ? base + 1 : base);
    return result;
}
