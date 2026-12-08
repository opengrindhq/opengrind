/**
 * @param {number[]} rods
 * @return {number}
 */
function tallestBillboard(rods) {
    const total = rods.reduce((a, b) => a + b, 0);
    // best[g] = the tallest the shorter post can be when the posts differ by g (-1: not reachable)
    let best = new Array(total + 1).fill(-1);
    best[0] = 0;
    for (const rod of rods) {
        const next = best.slice();  // leaving this rod out keeps every state
        for (let gap = 0; gap <= total; gap++) {
            if (best[gap] < 0) continue;
            const shorter = best[gap];
            next[gap + rod] = Math.max(next[gap + rod], shorter);  // the rod joins the taller post
            if (rod <= gap) {
                next[gap - rod] = Math.max(next[gap - rod], shorter + rod);
            } else {
                next[rod - gap] = Math.max(next[rod - gap], shorter + gap);
            }
        }
        best = next;
    }
    return best[0];
}
