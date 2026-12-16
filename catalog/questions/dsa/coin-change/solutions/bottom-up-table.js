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
        let fewest = unreachable;
        for (const coin of coins) {
            if (coin <= total) {
                const left = total - coin;
                fewest = Math.min(fewest, best[left] + 1);
            }
        }
        best[total] = fewest;
    }
    return best[amount] === unreachable ? -1 : best[amount];
}
