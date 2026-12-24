/**
 * @param {number} amount
 * @param {number[]} coins
 * @return {number}
 */
function change(amount, coins) {
    // ways[a]: combinations of the coins handled so far that pay exactly a.
    const ways = new Array(amount + 1).fill(0);
    ways[0] = 1;  // the empty combination
    for (const coin of coins) {
        // Upward, so ways[rest] already counts combinations that use this coin.
        for (let a = coin; a <= amount; a++) {
            const rest = a - coin;
            const skip = ways[a];  // combinations without this coin
            const use = ways[rest];  // combinations that use it at least once
            ways[a] = skip + use;
        }
    }
    return ways[amount];
}
