/**
 * @param {number} amount
 * @param {number[]} coins
 * @return {number}
 */
function change(amount, coins) {
    // Ways to pay `rest` with the coins from position i on.
    function count(i, rest) {
        if (rest === 0) {
            return 1;
        }
        if (i === coins.length) {
            return 0;
        }
        const coin = coins[i];
        const skip = count(i + 1, rest);
        let use = 0;
        const left = rest - coin;
        if (left >= 0) {
            use = count(i, left);  // stay on i: this coin may be used again
        }
        const ways = skip + use;
        return ways;
    }
    return count(0, amount);
}
