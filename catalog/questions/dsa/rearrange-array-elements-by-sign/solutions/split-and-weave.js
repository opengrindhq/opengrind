/**
 * @param {number[]} nums
 * @return {number[]}
 */
function rearrangeArray(nums) {
    const positives = [];
    const negatives = [];
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] > 0) {
            positives.push(nums[i]);
        } else {
            negatives.push(nums[i]);
        }
    }
    const result = [];
    // The counts are equal, so both lists run out together, and the positive always comes first.
    for (let k = 0; k < positives.length; k++) {
        result.push(positives[k]);
        result.push(negatives[k]);
    }
    return result;
}
