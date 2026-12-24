/**
 * @param {number[]} arrival
 * @param {number[]} departure
 * @return {number}
 */
function minPlatforms(arrival, departure) {
    let best = 0;
    for (const t of arrival) {
        let present = 0;
        for (let k = 0; k < arrival.length; k++) {
            if (arrival[k] <= t && t <= departure[k]) present++;
        }
        best = Math.max(best, present);
    }
    return best;
}
