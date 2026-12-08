/**
 * @param {number[]} nums
 * @param {number} val
 * @return {number[]}
 */
function removeElement(nums, val) {
    const kept = [];
    for (const number of nums) {
        if (number !== val) {
            kept.push(number);
        }
    }
    return kept;
}
