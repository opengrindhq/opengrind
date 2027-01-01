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
        const converted = x + largest;
        total += converted;
        answer.push(total);
    }
    return answer;
}
