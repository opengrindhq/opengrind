/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function permuteUnique(nums) {
    const sorted = nums.slice().sort((a, b) => a - b);
    const used = new Array(sorted.length).fill(false);
    const current = [];
    const result = [];

    const backtrack = () => {
        if (current.length === sorted.length) {
            result.push(current.slice());
            return;
        }
        for (let i = 0; i < sorted.length; i++) {
            if (used[i]) continue;
            // An equal value just before this one, still unused, means this branch was already tried.
            if (i > 0 && sorted[i] === sorted[i - 1] && !used[i - 1]) continue;
            used[i] = true;
            current.push(sorted[i]);
            backtrack();
            current.pop();
            used[i] = false;
        }
    };

    backtrack();
    return result;
}
