/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function constrainedSubsetSum(nums, k) {
    const bestEnding = []; // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
    // Positions still worth carrying from, their best sums decreasing from front to back. The front is at head.
    const window = [];
    let head = 0;
    let answer = nums[0];
    for (let i = 0; i < nums.length; i++) {
        const start = Math.max(0, i - k); // the furthest earlier pick in reach
        while (head < window.length && window[head] < start) {
            head++; // it is out of reach for good
        }
        // A negative sum is never carried: starting fresh is better.
        const carried = head < window.length ? Math.max(0, bestEnding[window[head]]) : 0;
        const total = nums[i] + carried;
        bestEnding.push(total);
        answer = Math.max(answer, total);
        while (window.length > head && bestEnding[window[window.length - 1]] <= total) {
            window.pop(); // no larger than total, and it goes out of reach sooner
        }
        window.push(i);
    }
    return answer;
}
