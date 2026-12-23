/**
 * @param {number[]} cardPoints
 * @param {number} k
 * @return {number}
 */
function maxScore(cardPoints, k) {
    const n = cardPoints.length;
    let best = 0;
    for (let leftCount = 0; leftCount <= k; leftCount++) {
        const rightCount = k - leftCount;
        const firstRight = n - rightCount;  // the first card taken from the right side
        let score = 0;
        for (let i = 0; i < leftCount; i++) score += cardPoints[i];
        for (let i = 0; i < rightCount; i++) score += cardPoints[firstRight + i];
        best = Math.max(best, score);
    }
    return best;
}
