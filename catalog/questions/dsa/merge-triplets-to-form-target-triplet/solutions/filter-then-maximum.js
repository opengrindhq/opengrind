/**
 * @param {number[][]} triplets
 * @param {number[]} target
 * @return {boolean}
 */
function mergeTriplets(triplets, target) {
    const best = [0, 0, 0];
    for (const t of triplets) {
        // A move never lowers a number, so a triplet above the target in any spot can never be used.
        if (t[0] <= target[0] && t[1] <= target[1] && t[2] <= target[2]) {
            for (let s = 0; s < 3; s++) best[s] = Math.max(best[s], t[s]);
        }
    }
    return best[0] === target[0] && best[1] === target[1] && best[2] === target[2];
}
