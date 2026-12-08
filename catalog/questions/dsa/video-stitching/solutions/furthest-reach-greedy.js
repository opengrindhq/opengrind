/**
 * @param {number[][]} clips
 * @param {number} time
 * @return {number}
 */
function videoStitching(clips, time) {
    // furthest[p] is the furthest end among clips that start at point p.
    const furthest = new Array(time + 1).fill(0);
    for (const [start, end] of clips) {
        if (start <= time) {
            furthest[start] = Math.max(furthest[start], end);
        }
    }
    let count = 0, covered = 0, reach = 0;
    for (let point = 0; point < time; point++) {
        reach = Math.max(reach, furthest[point]);
        if (point === covered) {
            // The cover has run out here: take the furthest clip that reaches past this point.
            if (reach <= point) {
                return -1;
            }
            count++;
            covered = reach;
            if (covered >= time) {
                break;
            }
        }
    }
    return covered >= time ? count : -1;
}
