/**
 * @param {number[]} nums
 * @return {number[]}
 */
function removeDuplicates(nums) {
    const kept = [];
    for (const value of nums) {
        if (!kept.includes(value)) {
            kept.push(value);
        }
    }
    return kept;
}
