/**
 * @param {number[]} houses
 * @param {number[]} heaters
 * @return {number}
 */
function findRadius(houses, heaters) {
    const ordered = [...heaters].sort((a, b) => a - b);
    const m = ordered.length;
    let radius = 0;
    for (const house of houses) {
        // Find the first heater at or past this house. lo ends at m when there is none.
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ordered[mid] >= house) hi = mid;
            else lo = mid + 1;
        }
        // A side with no heater counts as endlessly far away.
        const leftGap = lo > 0 ? house - ordered[lo - 1] : Infinity;
        const rightGap = lo < m ? ordered[lo] - house : Infinity;
        const nearest = Math.min(leftGap, rightGap);
        radius = Math.max(radius, nearest);
    }
    return radius;
}
