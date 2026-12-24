/**
 * @param {number[][]} slots1
 * @param {number[][]} slots2
 * @param {number} duration
 * @return {number[]}
 */
function meetingScheduler(slots1, slots2, duration) {
    let best = [];
    for (const first of slots1) {
        for (const second of slots2) {
            const start = Math.max(first[0], second[0]); // the later start
            const end = Math.min(first[1], second[1]); // the earlier end
            const length = end - start;
            if (length >= duration && (best.length === 0 || start < best[0])) {
                best = [start, start + duration];
            }
        }
    }
    return best;
}
