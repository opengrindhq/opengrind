/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @param {number} x
 * @return {number[]}
 */
function occurrencesOfElement(nums, queries, x) {
    const answer = [];
    for (const q of queries) {
        let seen = 0;
        let found = -1;
        for (let i = 0; i < nums.length; i++) {
            if (nums[i] === x) {
                seen++;
                if (seen === q) {
                    found = i;
                    break;
                }
            }
        }
        answer.push(found);
    }
    return answer;
}
