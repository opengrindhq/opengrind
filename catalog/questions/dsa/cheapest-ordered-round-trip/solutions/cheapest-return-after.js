/**
 * @param {number[]} departureCosts
 * @param {number[]} returnCosts
 * @return {number}
 */
function cheapestOrderedRoundTrip(departureCosts, returnCosts) {
    const n = departureCosts.length;
    if (n < 2) return -1;
    let cheapestReturn = returnCosts[n - 1];
    let best = departureCosts[n - 2] + cheapestReturn;
    for (let i = n - 2; i >= 0; i--) {
        const total = departureCosts[i] + cheapestReturn;
        best = Math.min(best, total);
        // Only now may day i be a return, for earlier departures.
        cheapestReturn = Math.min(cheapestReturn, returnCosts[i]);
    }
    return best;
}
