/**
 * @param {number[]} nums
 * @return {number}
 */
function averageValue(nums) {
    let total = 0;
    let count = 0;
    for (const n of nums) {
        // Even and divisible by 3 is the same as divisible by 6.
        if (n % 6 === 0) {
            total += n;
            count++;
        }
    }
    if (count === 0) {
        return 0;
    }
    return Math.floor(total / count);
}
