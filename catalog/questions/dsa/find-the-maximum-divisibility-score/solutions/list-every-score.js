/**
 * @param {number[]} nums
 * @param {number[]} divisors
 * @return {number}
 */
function maxDivScore(nums, divisors) {
    const scores = [];
    for (const d of divisors) {
        let score = 0;
        for (const x of nums) {
            const remainder = x % d;
            if (remainder === 0) {
                score++;
            }
        }
        scores.push(score);
    }
    let top = -1;
    for (const score of scores) {
        top = Math.max(top, score);
    }
    let bestDiv = -1;
    for (let i = 0; i < divisors.length; i++) {
        // Among the divisors with the top score, keep the smallest.
        if (scores[i] === top && (bestDiv === -1 || divisors[i] < bestDiv)) {
            bestDiv = divisors[i];
        }
    }
    return bestDiv;
}
