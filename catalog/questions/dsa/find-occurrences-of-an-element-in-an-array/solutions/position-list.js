/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @param {number} x
 * @return {number[]}
 */
function occurrencesOfElement(nums, queries, x) {
    const positions = [];
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === x) positions.push(i);
    }
    const count = positions.length;
    const answer = [];
    for (const q of queries) {
        const entry = q - 1;
        const found = q <= count ? positions[entry] : -1;
        answer.push(found);
    }
    return answer;
}
