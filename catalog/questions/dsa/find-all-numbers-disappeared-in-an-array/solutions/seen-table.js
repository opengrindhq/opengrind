/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findDisappearedNumbers(nums) {
    const n = nums.length;
    const seen = new Array(n + 1).fill(false);
    for (const x of nums) seen[x] = true;
    const missing = [];
    for (let v = 1; v <= n; v++) {
        if (!seen[v]) missing.push(v);
    }
    return missing;
}
