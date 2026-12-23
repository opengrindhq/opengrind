/**
 * @param {number} amount
 * @param {number[]} coins
 * @return {number}
 */
function change(amount, coins) {
    const n = coins.length;
    // memo[i][rest]: ways to pay rest with the coins from position i on.
    // -1 means not worked out yet.
    const memo = Array.from({ length: n }, () => new Array(amount + 1).fill(-1));
    function count(i, rest) {
        if (rest === 0) {
            return 1;
        }
        if (i === n) {
            return 0;
        }
        if (memo[i][rest] !== -1) {
            return memo[i][rest];
        }
        const coin = coins[i];
        const skip = count(i + 1, rest);
        let use = 0;
        const left = rest - coin;
        if (left >= 0) {
            use = count(i, left);
        }
        const ways = skip + use;
        memo[i][rest] = ways;
        return ways;
    }
    return count(0, amount);
}
