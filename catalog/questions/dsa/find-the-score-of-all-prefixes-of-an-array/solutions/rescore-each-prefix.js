/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findPrefixScore(nums) {
    const answer = [];
    for (let end = 0; end < nums.length; end++) {
        let largest = 0;
        const converted = []; // the conversion array of this prefix, built from the start
        for (let i = 0; i <= end; i++) {
            largest = Math.max(largest, nums[i]);
            converted.push(nums[i] + largest);
        }
        let total = 0;
        for (const value of converted) total += value;
        answer.push(total);
    }
    return answer;
}
