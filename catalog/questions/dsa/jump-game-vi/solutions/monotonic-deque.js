/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxResult(nums, k) {
    const best = [nums[0]]; // best[i]: the largest score of a walk that lands on i
    // Positions still worth jumping from, their scores decreasing from front to back. The front is at head.
    const candidates = [0];
    let head = 0;
    for (let i = 1; i < nums.length; i++) {
        const start = Math.max(0, i - k); // the furthest position that can jump to i
        if (candidates[head] < start) {
            head++; // it is out of reach for good
        }
        const source = candidates[head]; // the front holds the best score in reach
        const total = nums[i] + best[source];
        best.push(total);
        while (candidates.length > head && best[candidates[candidates.length - 1]] <= total) {
            candidates.pop(); // no larger than total, and it goes out of reach sooner
        }
        candidates.push(i);
    }
    return best[nums.length - 1];
}
