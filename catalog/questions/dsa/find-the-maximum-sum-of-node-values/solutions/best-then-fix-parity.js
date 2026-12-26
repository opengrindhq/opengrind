/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number[][]} edges
 * @return {number}
 */
function maximumValueSum(nums, k, edges) {
    let total = 0;
    let gains = 0;
    let cheapestChange = null;
    for (const x of nums) {
        const y = x ^ k;
        total += Math.max(x, y);
        if (y > x) {
            gains++;
        }
        const change = Math.abs(y - x);
        if (cheapestChange === null || change < cheapestChange) {
            cheapestChange = change;
        }
    }
    if (gains % 2 === 0) {
        return total;
    }
    // One node has to take its smaller value; the smallest gap costs the least.
    const answer = total - cheapestChange;
    return answer;
}
