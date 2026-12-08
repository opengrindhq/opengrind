/**
 * @param {number} n
 * @return {number}
 */
function numTilings(n) {
    const MOD = 1000000007;
    if (n <= 2) return n === 1 ? 1 : 2;
    let threeBack = 1, twoBack = 1, oneBack = 2;
    for (let i = 3; i <= n; i++) {
        const current = (2 * oneBack + threeBack) % MOD;
        threeBack = twoBack;
        twoBack = oneBack;
        oneBack = current;
    }
    return oneBack;
}
