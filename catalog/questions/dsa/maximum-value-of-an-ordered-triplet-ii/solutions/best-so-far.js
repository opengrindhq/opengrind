/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumTripletValue(nums) {
    let best = 0;
    let bestDiff = 0;  // largest nums[i] - nums[j] over the pairs seen so far
    let largest = 0;   // largest number seen so far
    for (const x of nums) {
        const value = bestDiff * x;      // x as the third number
        best = Math.max(best, value);
        const diff = largest - x;        // x as the second number
        bestDiff = Math.max(bestDiff, diff);
        largest = Math.max(largest, x);  // x as the first number, for later
    }
    return best;
}
