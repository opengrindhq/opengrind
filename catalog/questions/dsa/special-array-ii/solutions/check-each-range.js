/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function isArraySpecial(nums, queries) {
    const answers = [];
    for (const [left, right] of queries) {
        let special = true;
        for (let i = left + 1; i <= right; i++) {
            const prev = nums[i - 1];
            const cur = nums[i];
            const sameParity = (cur - prev) % 2 === 0;
            if (sameParity) {
                special = false;
            }
        }
        answers.push(special);
    }
    return answers;
}
