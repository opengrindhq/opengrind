/**
 * @param {number[]} nums
 * @return {number}
 */
function xorOfDuplicates(nums) {
    const seen = new Set();
    let answer = 0;
    for (const x of nums) {
        if (seen.has(x)) {
            answer ^= x;
        } else {
            seen.add(x);
        }
    }
    return answer;
}
