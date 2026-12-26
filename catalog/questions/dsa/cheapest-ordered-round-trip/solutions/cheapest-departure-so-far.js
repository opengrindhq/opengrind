/**
 * @param {number[]} departureCosts
 * @param {number[]} returnCosts
 * @return {number}
 */
function cheapestOrderedRoundTrip(departureCosts, returnCosts) {
    const n = departureCosts.length;
    if (n < 2) return -1;
    let cheapestDeparture = departureCosts[0];
    let best = cheapestDeparture + returnCosts[1];
    for (let j = 1; j < n; j++) {
        const total = cheapestDeparture + returnCosts[j];
        best = Math.min(best, total);
        // Only now may day j be a departure, for later returns.
        cheapestDeparture = Math.min(cheapestDeparture, departureCosts[j]);
    }
    return best;
}
