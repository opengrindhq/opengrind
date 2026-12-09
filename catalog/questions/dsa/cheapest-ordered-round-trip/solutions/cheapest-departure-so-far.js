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
        best = Math.min(best, cheapestDeparture + returnCosts[j]);
        // Only now may day j serve as a departure for later returns.
        cheapestDeparture = Math.min(cheapestDeparture, departureCosts[j]);
    }
    return best;
}
