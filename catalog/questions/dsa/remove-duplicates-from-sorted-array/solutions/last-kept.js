/**
 * @param {number[]} nums
 * @return {number[]}
 */
function removeDuplicates(nums) {
    const kept = [];
    for (const value of nums) {
        if (kept.length === 0 || kept[kept.length - 1] !== value) {
            kept.push(value);
        }
    }
    return kept;
}
