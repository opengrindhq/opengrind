/**
 * @param {number[]} nums
 * @return {number}
 */
function singleNumber(nums) {
    let answer = 0;
    for (let bit = 0; bit < 32; bit++) {
        let ones = 0;
        for (const x of nums) {
            ones += (x >>> bit) & 1;
        }
        if (ones % 3 !== 0) {
            answer |= 1 << bit;
        }
    }
    return answer;
}
