/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function subsetsWithDup(nums) {
    const sorted = nums.slice().sort((a, b) => a - b);
    const out = [];
    const path = [];

    function build(start) {
        out.push(path.slice());
        for (let i = start; i < sorted.length; i++) {
            // Equal values are next to each other, so a repeat at this level would start the same subset again.
            if (i > start && sorted[i] === sorted[i - 1]) continue;
            path.push(sorted[i]);
            build(i + 1);
            path.pop();
        }
    }

    build(0);
    return out;
}
