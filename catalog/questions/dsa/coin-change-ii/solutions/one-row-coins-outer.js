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
        // Upward, so ways[a - coin] already counts combinations that use this coin.
        for (let a = coin; a <= amount; a++) {
            ways[a] += ways[a - coin];
        }
    }
    return ways[amount];
}
