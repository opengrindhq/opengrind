/**
 * @param {number[]} departureCosts
 * @param {number[]} returnCosts
 * @return {number}
 */
function cheapestOrderedRoundTrip(departureCosts, returnCosts) {
    const n = departureCosts.length;
    if (n < 2) return -1;
    let best = Infinity;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const total = departureCosts[i] + returnCosts[j];
            if (total < best) best = total;
        }
    }
    return best;
}
