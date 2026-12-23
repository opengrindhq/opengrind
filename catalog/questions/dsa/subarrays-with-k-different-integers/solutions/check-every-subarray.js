/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function subarraysWithKDistinct(nums, k) {
    let total = 0;
    for (let start = 0; start < nums.length; start++) {
        const seen = new Set();
        let found = 0; // subarrays from this start with exactly k different values
        for (let end = start; end < nums.length; end++) {
            seen.add(nums[end]);
            if (seen.size > k) break; // every longer one holds these values too
            if (seen.size === k) found++;
        }
        total += found;
    }
    return total;
}
