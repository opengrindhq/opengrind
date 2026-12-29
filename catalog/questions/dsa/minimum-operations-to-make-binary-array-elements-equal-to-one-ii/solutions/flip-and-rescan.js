/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    // Rewrites the array for real each time a zero is met, then keeps scanning.
    const values = nums.slice();
    let ops = 0;
    for (let i = 0; i < values.length; i++) {
        if (values[i] === 0) {
            ops++;
            for (let j = i; j < values.length; j++) {
                values[j] ^= 1;
            }
        }
    }
    return ops;
}
