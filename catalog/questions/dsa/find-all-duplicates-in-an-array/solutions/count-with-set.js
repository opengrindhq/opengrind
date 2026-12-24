/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findDuplicates(nums) {
    const seen = new Set();
    const result = [];
    for (const x of nums) {
        if (seen.has(x)) {
            result.push(x);
        } else {
            seen.add(x);
        }
    }
    return result;
}
