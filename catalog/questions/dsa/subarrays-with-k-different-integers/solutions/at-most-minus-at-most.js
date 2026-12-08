/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function subarraysWithKDistinct(nums, k) {
    const atMost = (limit) => {
        if (limit === 0) return 0;
        const counts = new Map();
        let left = 0, total = 0;
        for (let right = 0; right < nums.length; right++) {
            counts.set(nums[right], (counts.get(nums[right]) || 0) + 1);
            while (counts.size > limit) {
                const remaining = counts.get(nums[left]) - 1;
                if (remaining === 0) counts.delete(nums[left]);
                else counts.set(nums[left], remaining);
                left++;
            }
            total += right - left + 1;
        }
        return total;
    };
    return atMost(k) - atMost(k - 1);
}
