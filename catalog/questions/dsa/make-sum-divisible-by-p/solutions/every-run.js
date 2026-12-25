/**
 * @param {number[]} nums
 * @param {number} p
 * @return {number}
 */
function minSubarray(nums, p) {
    const n = nums.length;
    let total = 0;
    for (const x of nums) total += x;
    if (total % p === 0) return 0;
    let best = -1;
    for (let start = 0; start < n; start++) {
        let removed = 0;
        for (let end = start; end < n; end++) {
            removed += nums[end];
            const kept = total - removed; // the sum of the values left over
            const leftover = kept % p;
            const length = end - start + 1;
            const works = length < n && leftover === 0; // never the whole list
            if (works && (best === -1 || length < best)) best = length;
        }
    }
    return best;
}
