/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const bits = nums.slice();
    const lastStart = bits.length - 3;
    let count = 0;
    for (let i = 0; i <= lastStart; i++) {
        if (bits[i] === 0) {
            // Every earlier window is decided, so only the one starting at i can fix entry i.
            for (let j = i; j < i + 3; j++) bits[j] ^= 1;
            count++;
        }
    }
    return bits.every(x => x === 1) ? count : -1;
}
