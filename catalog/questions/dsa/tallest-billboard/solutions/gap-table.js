/**
 * @param {number[]} rods
 * @return {number}
 */
function tallestBillboard(rods) {
    const total = rods.reduce((a, b) => a + b, 0);
    // best[gap] = the tallest the shorter post can be when the posts differ by gap (-1: not reached)
    const best = new Array(total + 1).fill(-1);
    best[0] = 0;
    for (const rod of rods) {
        const before = best.slice();  // best still holds these too: leaving the rod out
        for (let gap = 0; gap <= total; gap++) {
            const shorter = before[gap];
            if (shorter < 0) continue;
            // the rod joins the taller post: the gap grows, the shorter post stays
            const wider = gap + rod;
            best[wider] = Math.max(best[wider], shorter);
            // the rod joins the shorter post; if that passes the taller one, the posts swap roles
            let newGap, newShorter;
            if (rod <= gap) {
                newGap = gap - rod;
                newShorter = shorter + rod;
            } else {
                newGap = rod - gap;
                newShorter = shorter + gap;
            }
            best[newGap] = Math.max(best[newGap], newShorter);
        }
    }
    return best[0];
}
