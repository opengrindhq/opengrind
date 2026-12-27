/**
 * @param {number[]} stones
 * @param {number} k
 * @return {number}
 */
function mergeStones(stones, k) {
    const n = stones.length;
    if ((n - 1) % (k - 1) !== 0) return -1;
    const prefix = [0];
    for (const x of stones) prefix.push(prefix[prefix.length - 1] + x);
    // best[i][j]: the least cost to merge piles i to j as far as they go: to one pile, or to fewer than k.
    const best = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let length = 2; length <= n; length++) {
        const pilesLeft = (length - 1) % (k - 1) + 1;
        for (let i = 0; i + length - 1 < n; i++) {
            const j = i + length - 1;
            let cheapest = Infinity;
            // The left part ends as one pile, the right part is merged on its own.
            for (let m = i; m < j; m += k - 1) {
                const split = best[i][m] + best[m + 1][j];
                cheapest = Math.min(cheapest, split);
            }
            let cost = cheapest;
            if (pilesLeft === 1) { // a last move joins the final k piles, and pays for every stone
                const total = prefix[j + 1] - prefix[i];
                cost += total;
            }
            best[i][j] = cost;
        }
    }
    return best[0][n - 1];
}
