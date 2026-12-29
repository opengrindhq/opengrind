/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @return {number[]}
 */
function minOperations(nums, queries) {
    const answers = [];
    for (const target of queries) {
        let steps = 0;
        for (const value of nums) steps += Math.abs(value - target);
        answers.push(steps);
    }
    return answers;
}
