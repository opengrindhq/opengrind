/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number}
 */
function longestSubarray(nums, limit) {
    const largest = []; // positions whose values fall from front to back
    const smallest = []; // positions whose values rise from front to back
    let largestHead = 0; // where each front is: moving it is cheaper than shift()
    let smallestHead = 0;
    let left = 0;
    let best = 0;
    for (let right = 0; right < nums.length; right++) {
        const value = nums[right];
        while (largest.length > largestHead && nums[largest[largest.length - 1]] <= value) {
            largest.pop(); // no larger than value, and it leaves sooner
        }
        largest.push(right);
        while (smallest.length > smallestHead && nums[smallest[smallest.length - 1]] >= value) {
            smallest.pop(); // no smaller than value, and it leaves sooner
        }
        smallest.push(right);
        let high = nums[largest[largestHead]];
        let low = nums[smallest[smallestHead]];
        let spread = high - low;
        while (spread > limit) {
            const gone = left; // the leftmost value leaves the run
            left++;
            if (largest[largestHead] === gone) {
                largestHead++;
            }
            if (smallest[smallestHead] === gone) {
                smallestHead++;
            }
            high = nums[largest[largestHead]];
            low = nums[smallest[smallestHead]];
            spread = high - low;
        }
        const length = right - left + 1;
        best = Math.max(best, length);
    }
    return best;
}
