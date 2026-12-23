/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function subsetsWithDup(nums) {
    const ordered = nums.slice().sort((a, b) => a - b);
    const out = [];
    const path = [];

    function build(start) {
        out.push(path.slice());
        for (let i = start; i < ordered.length; i++) {
            // Equal values are next to each other. A repeat that is not the first choice here would start the same subset again.
            if (i > start && ordered[i] === ordered[i - 1]) continue;
            path.push(ordered[i]);
            build(i + 1);
            path.pop();
        }
    }

    build(0);
    return out;
}
