/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function permuteUnique(nums) {
    const seen = new Set();
    const result = [];
    const used = new Array(nums.length).fill(false);
    const p = [];

    // Fills p with every ordering of the positions, so equal values still count as separate copies.
    const permutations = () => {
        if (p.length === nums.length) {
            const key = p.join(",");
            if (!seen.has(key)) {
                seen.add(key);
                result.push(p.slice());
            }
            return;
        }
        for (let i = 0; i < nums.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            p.push(nums[i]);
            permutations();
            p.pop();
            used[i] = false;
        }
    };

    permutations();
    return result;
}
