/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minCapability(nums, k) {
    let low = Infinity, high = 0;
    for (const x of nums) {
        low = Math.min(low, x);
        high = Math.max(high, x);
    }
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        // Take the leftmost house under the limit, then skip its neighbour.
        let count = 0;
        let i = 0;
        while (i < nums.length) {
            if (nums[i] <= mid) {
                count++;
                i += 2;
            } else {
                i++;
            }
        }
        if (count >= k) {
            high = mid;
        } else {
            low = mid + 1;
        }
    }
    return low;
}
