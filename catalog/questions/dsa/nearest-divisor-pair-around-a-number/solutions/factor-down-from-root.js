/**
 * @param {number} num
 * @return {number[]}
 */
function closestDivisors(num) {
    let best = null;
    for (const target of [num + 1, num + 2]) {
        let a = Math.floor(Math.sqrt(target));
        while (target % a !== 0) a--;
        const pair = [a, target / a];
        if (best === null || pair[1] - pair[0] < best[1] - best[0]) best = pair;
    }
    return best;
}
