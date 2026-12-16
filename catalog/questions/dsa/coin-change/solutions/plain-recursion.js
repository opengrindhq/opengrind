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
                const left = rest - coin;
                const after = fewest(left);  // coins still needed after this one
                if (after !== -1) {
                    const count = after + 1;
                    if (best === -1 || count < best) {
                        best = count;
                    }
                }
            }
        }
        return best;
    }
    return fewest(amount);
}
