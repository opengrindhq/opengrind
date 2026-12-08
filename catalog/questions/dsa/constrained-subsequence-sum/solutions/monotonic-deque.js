/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function constrainedSubsetSum(nums, k) {
    const n = nums.length;
    const bestEnding = new Array(n).fill(0);
    // Positions whose best sums decrease from front to back; the front is the best pick still in reach.
    const window = [];
    let head = 0;
    let answer = nums[0];
    for (let i = 0; i < n; i++) {
        while (head < window.length && window[head] < i - k) {
            head++;
        }
        // Carrying a negative sum never helps, so the carry is at least zero.
        const carried = head < window.length ? Math.max(0, bestEnding[window[head]]) : 0;
        bestEnding[i] = nums[i] + carried;
        answer = Math.max(answer, bestEnding[i]);
        while (window.length > head && bestEnding[window[window.length - 1]] <= bestEnding[i]) {
            window.pop();
        }
        window.push(i);
    }
    return answer;
}
