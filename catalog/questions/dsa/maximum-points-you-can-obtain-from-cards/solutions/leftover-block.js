/**
 * @param {number[]} cardPoints
 * @param {number} k
 * @return {number}
 */
function maxScore(cardPoints, k) {
    const n = cardPoints.length;
    // The cards left behind form one block of this length, whatever the split.
    const block = n - k;
    let total = 0;
    for (const p of cardPoints) total += p;
    let current = 0;
    for (let i = 0; i < block; i++) current += cardPoints[i];
    let cheapest = current;
    for (let right = block; right < n; right++) {
        // The block slides one card on, to cover start..right.
        const start = right - block + 1;
        const entering = cardPoints[right];
        const leaving = cardPoints[start - 1];
        current += entering - leaving;
        cheapest = Math.min(cheapest, current);
    }
    return total - cheapest;
}
