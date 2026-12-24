/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function canPartitionKSubsets(nums, k) {
    const total = nums.reduce((a, b) => a + b, 0);
    if (total % k !== 0) return false;
    const target = total / k;
    nums = [...nums].sort((a, b) => b - a);
    if (nums[0] > target) return false;
    const buckets = new Array(k).fill(0);

    function place(i) {
        if (i === nums.length) return true;
        const x = nums[i];
        const tried = new Set();
        for (let j = 0; j < k; j++) {
            // Buckets with the same sum are interchangeable: try one of each.
            if (buckets[j] + x <= target && !tried.has(buckets[j])) {
                tried.add(buckets[j]);
                buckets[j] += x;
                if (place(i + 1)) return true;
                buckets[j] -= x;
            }
        }
        return false;
    }

    return place(0);
}
