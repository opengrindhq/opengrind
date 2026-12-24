/**
 * @param {number} n
 * @return {number}
 */
function numTilings(n) {
    const MOD = 1000000007;
    // counts[w] is how many covers a board w columns wide has. An empty board has one: no tiles.
    const counts = [1];
    for (let width = 1; width <= n; width++) {
        // shares[left] is how many covers have their last block starting after `left` columns.
        const shares = [];
        let total = 0;
        for (let left = 0; left < width; left++) {
            const block = width - left;
            const ways = block <= 2 ? 1 : 2;
            shares.push(ways * counts[left]);
            total = (total + shares[left]) % MOD;
        }
        counts.push(total);
    }
    return counts[n];
}
