/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function maxSlidingWindow(nums, k) {
    const window = []; // positions still waiting, their values decreasing from front to back
    let front = 0; // where the front of the deque is in the list
    const result = [];
    for (let i = 0; i < nums.length; i++) {
        const start = Math.max(0, i - k + 1); // the window is start..i
        // The front has left the window.
        if (front < window.length && window[front] < start) front++;
        // Now and then, cut off the places already left, so the list never holds more than 2k.
        if (front === k) {
            window.splice(0, front);
            front = 0;
        }
        // The back is no larger than the new number, and it leaves sooner.
        while (window.length > front && nums[window[window.length - 1]] <= nums[i]) window.pop();
        window.push(i);
        if (i >= k - 1) {
            const largest = nums[window[front]];
            result.push(largest);
        }
    }
    return result;
}
