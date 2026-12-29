/**
 * @param {number} n
 * @param {number[][]} restrictions
 * @return {number}
 */
function maxBuilding(n, restrictions) {
    // Building 1 is fixed at height 0, so it joins the limits as well.
    const limits = [[1, 0], ...restrictions];
    let best = 0;
    for (let i = 1; i <= n; i++) {
        // Walking away from a limited building, the row can climb by at most 1 at each step.
        let height = Infinity;
        for (const [building, limit] of limits) {
            const allowed = limit + Math.abs(i - building);
            height = Math.min(height, allowed);
        }
        best = Math.max(best, height);
    }
    return best;
}
