/**
 * @param {number} amount
 * @param {number[]} coins
 * @return {number}
 */
function change(amount, coins) {
    const n = coins.length;
    // ways[i][a]: combinations of the coins from i on that pay exactly a. Row n has no coins left.
    const ways = Array.from({ length: n + 1 }, () => new Array(amount + 1).fill(0));
    for (let i = 0; i <= n; i++) {
        ways[i][0] = 1;  // paying nothing: the empty combination
    }
    for (let i = n - 1; i >= 0; i--) {
        const coin = coins[i];
        for (let a = 1; a <= amount; a++) {
            const skip = ways[i + 1][a];  // never use coins[i]
            let use = 0;
            const rest = a - coin;
            if (rest >= 0) {
                use = ways[i][rest];  // use it at least once; same row, so again is allowed
            }
            ways[i][a] = skip + use;
        }
    }
    return ways[0][amount];
}
