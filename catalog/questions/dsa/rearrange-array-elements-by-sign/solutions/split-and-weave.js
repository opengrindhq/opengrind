/**
 * @param {number[]} nums
 * @return {number[]}
 */
function rearrangeArray(nums) {
    const result = new Array(nums.length);
    // Positives fill the even slots in order, negatives fill the odd slots in order.
    let nextPositive = 0;
    let nextNegative = 1;
    for (const x of nums) {
        if (x > 0) {
            result[nextPositive] = x;
            nextPositive += 2;
        } else {
            result[nextNegative] = x;
            nextNegative += 2;
        }
    }
    return result;
}
