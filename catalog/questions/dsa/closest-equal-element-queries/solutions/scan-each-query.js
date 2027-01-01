/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @return {number[]}
 */
function solveQueries(nums, queries) {
    const n = nums.length;
    const answers = [];
    for (const q of queries) {
        let best = -1;
        for (let j = 0; j < n; j++) {
            if (j === q || nums[j] !== nums[q]) continue;
            const straight = Math.abs(j - q);
            const around = n - straight;
            const gap = Math.min(straight, around);
            if (best === -1 || gap < best) best = gap;
        }
        answers.push(best);
    }
    return answers;
}
