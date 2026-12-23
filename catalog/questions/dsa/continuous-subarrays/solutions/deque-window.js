/**
 * @param {number[]} nums
 * @return {number}
 */
function continuousSubarrays(nums) {
    const highs = []; // positions whose values fall from front to back
    const lows = []; // positions whose values rise from front to back
    let highHead = 0; // where each front is: moving it is cheaper than shift()
    let lowHead = 0;
    let left = 0;
    let total = 0;
    for (let right = 0; right < nums.length; right++) {
        const value = nums[right];
        while (highs.length > highHead && nums[highs[highs.length - 1]] <= value) {
            highs.pop(); // no larger than value, and it leaves sooner
        }
        highs.push(right);
        while (lows.length > lowHead && nums[lows[lows.length - 1]] >= value) {
            lows.pop(); // no smaller than value, and it leaves sooner
        }
        lows.push(right);
        let high = nums[highs[highHead]];
        let low = nums[lows[lowHead]];
        let span = high - low;
        while (span > 2) {
            const gone = left; // the leftmost value leaves the window
            left++;
            if (highs[highHead] === gone) {
                highHead++;
            }
            if (lows[lowHead] === gone) {
                lowHead++;
            }
            high = nums[highs[highHead]];
            low = nums[lows[lowHead]];
            span = high - low;
        }
        const count = right - left + 1; // the runs that end at right
        total += count;
    }
    return total;
}
