/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function permuteUnique(nums) {
    nums = nums.slice().sort((a, b) => a - b);
    const used = new Array(nums.length).fill(false);
    const current = [];
    const result = [];

    const backtrack = () => {
        if (current.length === nums.length) {
            result.push(current.slice());
            return;
        }
        for (let i = 0; i < nums.length; i++) {
            if (used[i]) continue;
            // An equal value just before this one, still unused, means this branch was already tried.
            const repeat = i > 0 && nums[i] === nums[i - 1] && !used[i - 1];
            if (repeat) continue;
            used[i] = true;
            current.push(nums[i]);
            backtrack();
            current.pop();
            used[i] = false;
        }
    };

    backtrack();
    return result;
}
