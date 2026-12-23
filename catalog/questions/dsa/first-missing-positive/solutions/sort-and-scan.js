/**
 * @param {number[]} nums
 * @return {number}
 */
function firstMissingPositive(nums) {
    nums.sort((a, b) => a - b);
    let answer = 1;
    for (const x of nums) {
        if (x === answer) {
            answer++;
        } else if (x > answer) {
            break;
        }
    }
    return answer;
}
