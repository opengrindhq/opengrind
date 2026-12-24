/**
 * @param {number[]} rods
 * @return {number}
 */
function tallestBillboard(rods) {
    const total = rods.reduce((a, b) => a + b, 0);
    // best[gap] = the tallest the shorter post can be when the posts differ by gap (-1: not reached)
    let best = new Array(total + 1).fill(-1);
    best[0] = 0;
    for (const rod of rods) {
        const nxt = best.slice();  // leaving this rod out keeps every entry
        for (let gap = 0; gap <= total; gap++) {
            const shorter = best[gap];
            if (shorter < 0) continue;
            // the rod joins the taller post: the gap grows, the shorter post stays
            const wider = gap + rod;
            nxt[wider] = Math.max(nxt[wider], shorter);
            // the rod joins the shorter post; if that passes the taller one, the posts swap roles
            let newGap, newShorter;
            if (rod <= gap) {
                newGap = gap - rod;
                newShorter = shorter + rod;
            } else {
                newGap = rod - gap;
                newShorter = shorter + gap;
            }
            nxt[newGap] = Math.max(nxt[newGap], newShorter);
        }
        best = nxt;
    }
    return best[0];
}
