/**
 * @param {number[]} coins
 * @param {number} amount
 * @return {number}
 */
function coinChange(coins, amount) {
    // amount + 1 coins is more than any real answer needs, so it marks "can't be paid".
    const unreachable = amount + 1;
    const best = new Array(amount + 1).fill(unreachable);
    best[0] = 0;
    for (let total = 1; total <= amount; total++) {
        for (const coin of coins) {
            if (coin <= total && best[total - coin] + 1 < best[total]) {
                best[total] = best[total - coin] + 1;
            }
        }
    }
    return best[amount] === unreachable ? -1 : best[amount];
}
