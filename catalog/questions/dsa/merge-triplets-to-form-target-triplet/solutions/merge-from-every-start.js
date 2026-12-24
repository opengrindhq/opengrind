/**
 * @param {number[][]} triplets
 * @param {number[]} target
 * @return {boolean}
 */
function mergeTriplets(triplets, target) {
    // A move never lowers a number, so a triplet above the target in any spot can never be used.
    const fits = triplets.filter((t) => t[0] <= target[0] && t[1] <= target[1] && t[2] <= target[2]);
    let answer = false;
    for (const start of fits) {
        const best = [...start];
        for (const other of fits) {
            for (let s = 0; s < 3; s++) best[s] = Math.max(best[s], other[s]);
        }
        if (best[0] === target[0] && best[1] === target[1] && best[2] === target[2]) answer = true;
    }
    return answer;
}
