/**
 * @param {number} n
 * @return {number}
 */
function twoEggDrop(n) {
    // worst[k]: the fewest drops that always settle k floors with two eggs
    const worst = new Array(n + 1).fill(0);
    for (let k = 1; k <= n; k++) {
        let best = n;
        for (let x = 1; x <= k; x++) {
            // Drop first from floor x. A break leaves x - 1 floors, and the last egg climbs them one by one.
            // A survival leaves the k - x floors above, with both eggs.
            const ifBreaks = x - 1;
            const ifSurvives = worst[k - x];
            const worse = Math.max(ifBreaks, ifSurvives);
            best = Math.min(best, worse);
        }
        worst[k] = best + 1;
    }
    return worst[n];
}
