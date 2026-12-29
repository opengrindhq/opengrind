/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSum(nums) {
    const digits = [];  // the largest digit of each number
    for (const x of nums) {
        let digit = 0;
        for (let rest = x; rest > 0; rest = Math.floor(rest / 10)) {
            digit = Math.max(digit, rest % 10);
        }
        digits.push(digit);
    }
    let best = -1;
    for (let i = 0; i < nums.length - 1; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const total = nums[i] + nums[j];
            if (digits[i] === digits[j]) {
                best = Math.max(best, total);
            }
        }
    }
    return best;
}
