/**
 * @param {number[][]} clips
 * @param {number} time
 * @return {number}
 */
function videoStitching(clips, time) {
    // best[t] is the fewest clips that cover the stretch from 0 to t.
    const unreachable = Infinity;
    const best = new Array(time + 1).fill(unreachable);
    best[0] = 0;
    for (let t = 1; t <= time; t++) {
        let fewest = unreachable;
        let cameFrom = 0; // where the last clip starts, in the cheapest cover found
        for (const [start, end] of clips) {
            // The last clip must show the second just before t, and the clips before it cover 0 to its start.
            if (start < t && t <= end && best[start] + 1 < fewest) {
                fewest = best[start] + 1;
                cameFrom = start;
            }
        }
        best[t] = fewest;
    }
    return best[time] < unreachable ? best[time] : -1;
}
