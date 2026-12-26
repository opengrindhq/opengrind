/**
 * @param {number[]} nums
 * @return {boolean[]}
 */
function prefixesDivBy5(nums) {
    const answer = [];
    let remainder = 0;
    for (const bit of nums) {
        const total = remainder * 2 + bit;
        remainder = total % 5;
        answer.push(remainder === 0);
    }
    return answer;
}
