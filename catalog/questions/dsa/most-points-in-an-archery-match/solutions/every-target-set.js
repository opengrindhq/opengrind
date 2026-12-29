/**
 * @param {number} numArrows
 * @param {number[]} aliceArrows
 * @return {number[]}
 */
function maximumBobPoints(numArrows, aliceArrows) {
    let bestPoints = -1, bestMask = 0;
    for (let mask = 0; mask < (1 << 12); mask++) {
        let arrows = 0, points = 0;
        for (let target = 0; target < 12; target++) {
            if ((mask >> target) & 1) {
                // Winning a target takes one more arrow than Alice put there.
                arrows += aliceArrows[target] + 1;
                points += target;
            }
        }
        if (arrows <= numArrows && points > bestPoints) {
            bestPoints = points;
            bestMask = mask;
        }
    }
    const bob = new Array(12).fill(0);
    let used = 0;
    for (let target = 0; target < 12; target++) {
        if ((bestMask >> target) & 1) {
            bob[target] = aliceArrows[target] + 1;
            used += bob[target];
        }
    }
    // Spare arrows go to target 0, which is worth no points.
    bob[0] += numArrows - used;
    return bob;
}
