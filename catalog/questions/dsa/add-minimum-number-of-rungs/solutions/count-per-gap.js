/**
 * @param {number[]} rungs
 * @param {number} dist
 * @return {number}
 */
function addRungs(rungs, dist) {
    let added = 0;
    let height = 0;
    for (const rung of rungs) {
        const gap = rung - height;
        if (gap > dist) {
            // The top of the gap already has a rung, so count the full climbs that end below it.
            const need = Math.floor((gap - 1) / dist);
            added += need;
        }
        height = rung;
    }
    return added;
}
