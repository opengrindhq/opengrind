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
        // Rob the leftmost house within the limit, then skip its neighbour.
        let count = 0;
        let i = 0;
        while (i < nums.length) {
            const amount = nums[i];
            if (amount <= mid) {
                count++;
                i += 2;
            } else {
                i++;
            }
        }
        if (count >= k) {
            high = mid;  // every bigger limit works too; mid may still be the smallest
        } else {
            low = mid + 1;  // mid is too small, so every smaller limit is too
        }
    }
    return low;
}
