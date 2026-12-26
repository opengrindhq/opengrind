/**
 * @param {number[][]} piles
 * @param {number} k
 * @return {number}
 */
function maxValueOfCoins(piles, k) {
    // Best total from piles i onward, taking at most `left` coins.
    function bestFrom(i, left) {
        if (left === 0) {
            return 0;
        }
        const fits = Math.min(piles[i].length, left); // the most coins this pile can give
        let best = 0;
        let total = 0; // value of this pile's top t coins
        for (let t = 0; t <= fits; t++) {
            if (t > 0) {
                total += piles[i][t - 1];
            }
            const after = i + 1 < piles.length ? bestFrom(i + 1, left - t) : 0;
            best = Math.max(best, total + after);
        }
        return best;
    }

    const result = bestFrom(0, k);
    return result;
}
