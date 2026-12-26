/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumOperations(nums) {
    let count = 0;
    for (const x of nums) {
        const remainder = x % 3;
        if (remainder !== 0) {
            count++;
        }
    }
    return count;
}
