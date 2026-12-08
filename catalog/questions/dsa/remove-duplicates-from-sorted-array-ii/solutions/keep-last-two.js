/**
 * @param {number[]} nums
 * @return {number[]}
 */
function removeDuplicates(nums) {
    const kept = [];
    for (const x of nums) {
        // In a sorted list, a value is extra only when the two kept values before it are already equal to it.
        if (kept.length < 2 || kept[kept.length - 2] !== x) {
            kept.push(x);
        }
    }
    return kept;
}
