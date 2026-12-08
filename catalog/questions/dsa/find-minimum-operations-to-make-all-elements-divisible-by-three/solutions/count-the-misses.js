/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumOperations(nums) {
    let count = 0;
    for (const x of nums) {
        if (x % 3 !== 0) {
            count++;
        }
    }
    return count;
}
