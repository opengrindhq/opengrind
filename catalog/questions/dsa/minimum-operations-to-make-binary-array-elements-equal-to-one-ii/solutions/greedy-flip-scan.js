/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    let ops = 0;
    let flipped = 0;  // 1 when an odd number of flips reach the value we are at
    for (const x of nums) {
        const value = x ^ flipped;  // what this value reads after the flips so far
        if (value === 0) {  // only a flip starting here can mend it
            ops++;
            flipped ^= 1;
        }
    }
    return ops;
}
