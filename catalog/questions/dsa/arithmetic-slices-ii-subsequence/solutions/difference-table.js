/**
 * @param {number[]} nums
 * @return {number}
 */
function numberOfArithmeticSlices(nums) {
    const n = nums.length;
    const ways = Array.from({ length: n }, () => new Map());
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < i; j++) {
            const d = nums[i] - nums[j];
            const extend = ways[j].get(d) || 0;
            total += extend;
            ways[i].set(d, (ways[i].get(d) || 0) + extend + 1);
        }
    }
    return total;
}
