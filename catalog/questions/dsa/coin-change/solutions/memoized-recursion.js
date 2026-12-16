/**
 * @param {number[]} coins
 * @param {number} amount
 * @return {number}
 */
function coinChange(coins, amount) {
    // amount + 1 coins is more than any real answer needs, so it marks "can't be paid".
    const unreachable = amount + 1;
    // -1 marks a remainder not worked out yet.
    const memo = new Array(amount + 1).fill(-1);
    memo[0] = 0;
    function fewest(rest) {
        if (memo[rest] !== -1) {
            return memo[rest];
        }
        let best = unreachable;
        for (const coin of coins) {
            if (coin <= rest) {
                best = Math.min(best, fewest(rest - coin) + 1);
            }
        }
        // Cache unreachable remainders too, or they are explored again and again.
        memo[rest] = best;
        return best;
    }
    const result = fewest(amount);
    return result === unreachable ? -1 : result;
}
