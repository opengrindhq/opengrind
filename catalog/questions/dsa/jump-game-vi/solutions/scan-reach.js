/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxResult(nums, k) {
    const best = [nums[0]]; // best[i]: the largest score of a walk that lands on i
    for (let i = 1; i < nums.length; i++) {
        const start = Math.max(0, i - k); // the furthest position that can jump to i
        let source = start; // the position to jump from: the best score in reach
        for (let j = start; j < i; j++) {
            if (best[j] > best[source]) source = j;
        }
        best.push(nums[i] + best[source]);
    }
    return best[nums.length - 1];
}
