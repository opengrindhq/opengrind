/**
 * @param {number} numArrows
 * @param {number[]} aliceArrows
 * @return {number[]}
 */
function maximumBobPoints(numArrows, aliceArrows) {
    let bestPoints = -1, bestMask = 0;
    for (let mask = 0; mask < (1 << 12); mask++) {
        let arrows = 0, points = 0;
        for (let s = 0; s < 12; s++) {
            if ((mask >> s) & 1) {
                // Winning a target takes one more arrow than Alice put there.
                arrows += aliceArrows[s] + 1;
                points += s;
            }
        }
        if (arrows <= numArrows && points > bestPoints) {
            bestPoints = points;
            bestMask = mask;
        }
    }
    const bob = new Array(12).fill(0);
    let used = 0;
    for (let s = 0; s < 12; s++) {
        if ((bestMask >> s) & 1) {
            bob[s] = aliceArrows[s] + 1;
            used += bob[s];
        }
    }
    // Spare arrows go to target 0, which is worth no points.
    bob[0] += numArrows - used;
    return bob;
}
