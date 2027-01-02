/**
 * @param {number[]} nums
 * @return {number}
 */
function xorOfDuplicates(nums) {
    let answer = 0;
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        let twin = -1;
        for (let j = i + 1; j < nums.length; j++) {
            if (nums[j] === value) {
                twin = j;
            }
        }
        if (twin !== -1) {
            answer ^= value;
        }
    }
    return answer;
}
