/**
 * @param {number[]} rolls
 * @param {number} mean
 * @param {number} n
 * @return {number[]}
 */
function missingRolls(rolls, mean, n) {
    // The average fixes the total of every roll together, so it fixes what the lost rolls add up to.
    const total = mean * (rolls.length + n);
    const known = rolls.reduce((a, b) => a + b, 0);
    const needed = total - known;
    // n dice show at least n (all ones) and at most 6 * n (all sixes).
    if (needed < n || needed > 6 * n) return [];
    const result = [];
    // Every lost roll gets the same share; the first `extra` of them get one more.
    const base = Math.floor(needed / n), extra = needed % n;
    for (let i = 0; i < n; i++) result.push(i < extra ? base + 1 : base);
    return result;
}
