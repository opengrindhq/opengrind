/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumBitwiseAnd(nums) {
    let answer = 0;
    for (let bit = 29; bit >= 0; bit--) {
        const candidate = answer | (1 << bit);
        let count = 0;
        for (const x of nums) {
            if ((x & candidate) === candidate) count++;
        }
        if (count >= 2) answer = candidate;
    }
    return answer;
}
