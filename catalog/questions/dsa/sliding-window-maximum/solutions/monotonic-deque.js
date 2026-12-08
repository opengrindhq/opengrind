/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function maxSlidingWindow(nums, k) {
    const window = [];  // indices, with their values decreasing from front to back
    let front = 0;
    const result = [];
    for (let i = 0; i < nums.length; i++) {
        if (front < window.length && window[front] <= i - k) front++;
        while (window.length > front && nums[window[window.length - 1]] <= nums[i]) window.pop();
        window.push(i);
        if (i >= k - 1) result.push(nums[window[front]]);
    }
    return result;
}
