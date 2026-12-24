/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function containsNearbyDuplicate(nums, k) {
    const lastSeen = new Map();
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        const last = lastSeen.get(value); // the nearest earlier copy, if there is one
        if (last !== undefined) {
            const gap = i - last;
            if (gap <= k) {
                return true;
            }
        }
        lastSeen.set(value, i);
    }
    return false;
}
