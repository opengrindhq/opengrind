/**
 * @param {number[]} heights
 * @param {number} bricks
 * @param {number} ladders
 * @return {number}
 */
function furthestBuilding(heights, bricks, ladders) {
    // most[j]: the most bricks left after the climbs so far, having used exactly j ladders. -1 means impossible.
    let most = new Array(ladders + 1).fill(-1);
    most[0] = bricks;
    for (let i = 0; i + 1 < heights.length; i++) {
        const climb = heights[i + 1] - heights[i];
        const nxt = new Array(ladders + 1).fill(-1);
        let alive = false;
        for (let used = 0; used <= ladders; used++) {
            const left = most[used];
            if (left < 0) continue;
            if (climb <= 0) {
                nxt[used] = Math.max(nxt[used], left);
                alive = true;
                continue;
            }
            if (left >= climb) {
                nxt[used] = Math.max(nxt[used], left - climb);
                alive = true;
            }
            if (used < ladders) {
                nxt[used + 1] = Math.max(nxt[used + 1], left);
                alive = true;
            }
        }
        if (!alive) return i;
        most = nxt;
    }
    return heights.length - 1;
}
