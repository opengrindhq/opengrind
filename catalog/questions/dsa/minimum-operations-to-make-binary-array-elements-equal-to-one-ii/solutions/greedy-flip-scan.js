/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    let ops = 0;
    let flipped = 0;
    for (const x of nums) {
        if (x === flipped) {
            ops++;
            flipped ^= 1;
        }
    }
    return ops;
}
