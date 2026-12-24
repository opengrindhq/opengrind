/**
 * @param {number[]} nums
 * @return {number}
 */
function numberOfArithmeticSlices(nums) {
    const n = nums.length;
    // ways[i] maps each step to how many runs of two or more values end at position i with that step.
    const ways = Array.from({ length: n }, () => new Map());
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < i; j++) {
            const step = nums[i] - nums[j];
            const extend = ways[j].get(step) || 0; // runs ending at j that nums[i] can join
            total += extend; // each now has three or more values
            const kept = ways[i].get(step) || 0; // an equal value earlier may have given this step already
            const count = kept + extend + 1; // the 1 is the pair (j, i), a new run of two
            ways[i].set(step, count);
        }
    }
    return total;
}
