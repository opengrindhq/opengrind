/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function constrainedSubsetSum(nums, k) {
    const bestEnding = []; // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
    let answer = nums[0];
    for (let i = 0; i < nums.length; i++) {
        const start = Math.max(0, i - k); // the furthest earlier pick in reach
        let carried = 0; // starting fresh at i carries nothing
        for (let j = start; j < i; j++) {
            carried = Math.max(carried, bestEnding[j]);
        }
        bestEnding.push(nums[i] + carried);
        answer = Math.max(answer, bestEnding[i]);
    }
    return answer;
}
