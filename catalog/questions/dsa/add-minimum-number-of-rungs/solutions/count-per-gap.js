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
        if (gap > dist) added += Math.floor((gap - 1) / dist);
        height = rung;
    }
    return added;
}
