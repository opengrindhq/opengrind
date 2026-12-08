/**
 * @param {number[]} nums
 * @param {number[]} divisors
 * @return {number}
 */
function maxDivScore(nums, divisors) {
    let bestDiv = -1, bestScore = -1;
    for (const d of divisors) {
        let score = 0;
        for (const x of nums) {
            if (x % d === 0) {
                score++;
            }
        }
        // A higher score wins; on a tie the smaller divisor wins.
        if (score > bestScore || (score === bestScore && d < bestDiv)) {
            bestDiv = d;
            bestScore = score;
        }
    }
    return bestDiv;
}
