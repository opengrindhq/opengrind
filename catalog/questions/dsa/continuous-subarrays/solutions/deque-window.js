/**
 * @param {number[]} nums
 * @return {number}
 */
function continuousSubarrays(nums) {
    // Each list is used as a deque: pushes and pops at the back, and a head index for the front.
    const highs = [], lows = [];
    let highHead = 0, lowHead = 0;
    let left = 0, total = 0;
    for (let right = 0; right < nums.length; right++) {
        const value = nums[right];
        while (highs.length > highHead && nums[highs[highs.length - 1]] <= value) highs.pop();
        highs.push(right);
        while (lows.length > lowHead && nums[lows[lows.length - 1]] >= value) lows.pop();
        lows.push(right);
        while (nums[highs[highHead]] - nums[lows[lowHead]] > 2) {
            left++;
            if (highs[highHead] < left) highHead++;
            if (lows[lowHead] < left) lowHead++;
        }
        total += right - left + 1;
    }
    return total;
}
