/**
 * @param {number[][]} piles
 * @param {number} k
 * @return {number}
 */
function maxValueOfCoins(piles, k) {
    // best[j]: the most value from the stacks seen so far, taking at most j coins
    let best = new Array(k + 1).fill(0);
    for (const pile of piles) {
        // prefix[t] is the value of the top t coins. Only k coins can ever be taken.
        const prefix = [0];
        for (let i = 0; i < pile.length && i < k; i++) {
            prefix.push(prefix[prefix.length - 1] + pile[i]);
        }
        const next = best.slice();
        for (let j = 1; j <= k; j++) {
            for (let t = 1; t < prefix.length && t <= j; t++) {
                next[j] = Math.max(next[j], best[j - t] + prefix[t]);
            }
        }
        best = next;
    }
    return best[k];
}
