/**
 * @param {number} n
 * @return {number}
 */
function numTilings(n) {
    const MOD = 1000000007;
    // The counts for the three widths before `width`. An empty board has one cover: no tiles.
    let threeBack = 0, twoBack = 0, oneBack = 1;
    for (let width = 1; width <= n; width++) {
        // One cover for one column, two covers for two.
        const count = width <= 2 ? width : (2 * oneBack + threeBack) % MOD;
        threeBack = twoBack;
        twoBack = oneBack;
        oneBack = count;
    }
    return oneBack;
}
