/**
 * @param {number[]} nums
 * @return {boolean[]}
 */
function prefixesDivBy5(nums) {
    const answer = [];
    for (let i = 0; i < nums.length; i++) {
        const value = BigInt("0b" + nums.slice(0, i + 1).join(""));
        const remainder = value % 5n;
        answer.push(remainder === 0n);
    }
    return answer;
}
