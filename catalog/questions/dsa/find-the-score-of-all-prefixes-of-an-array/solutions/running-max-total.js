/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findPrefixScore(nums) {
    let largest = 0;
    let total = 0;
    const answer = [];
    for (const x of nums) {
        if (x > largest) largest = x;
        total += x + largest;
        answer.push(total);
    }
    return answer;
}
