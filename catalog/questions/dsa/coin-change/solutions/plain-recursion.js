/**
 * @param {number[]} coins
 * @param {number} amount
 * @return {number}
 */
function coinChange(coins, amount) {
    // Fewest coins that pay exactly `rest`, or -1 if it can't be paid.
    function fewest(rest) {
        if (rest === 0) {
            return 0;
        }
        let best = -1;
        for (const coin of coins) {
            if (coin <= rest) {
                const sub = fewest(rest - coin);
                if (sub !== -1 && (best === -1 || sub + 1 < best)) {
                    best = sub + 1;
                }
            }
        }
        return best;
    }
    return fewest(amount);
}
