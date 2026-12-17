/**
 * @param {number[]} nums
 * @return {number}
 */
function maxProduct(nums) {
    let best = nums[0];
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        let product = 1;
        for (let j = i; j < n; j++) {
            product *= nums[j];
            best = Math.max(best, product);
        }
    }
    return best;
}
