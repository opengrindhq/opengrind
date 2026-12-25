/**
 * @param {number[][]} piles
 * @param {number} k
 * @return {number}
 */
function maxValueOfCoins(piles, k) {
    // best[j]: the most value from the piles seen so far, taking at most j coins
    let best = new Array(k + 1).fill(0);
    for (const pile of piles) {
        // prefix[t] is the value of the top t coins. Only k coins can ever be taken.
        const prefix = [0];
        for (let i = 0; i < pile.length && i < k; i++) {
            prefix.push(prefix[i] + pile[i]);
        }
        const prev = best;
        best = prev.slice(); // taking none of this pile
        for (let j = 1; j <= k; j++) {
            for (let t = 1; t < prefix.length && t <= j; t++) {
                const rest = j - t; // coins left for the piles before
                const total = prev[rest] + prefix[t];
                best[j] = Math.max(best[j], total);
            }
        }
    }
    return best[k];
}
