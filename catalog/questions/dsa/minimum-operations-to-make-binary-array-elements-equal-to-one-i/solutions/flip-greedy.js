/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const bits = nums.slice();
    const n = bits.length;
    let count = 0;
    for (let i = 0; i + 2 < n; i++) {
        if (bits[i] === 0) {
            // This window is the only one that can fix entry i, so it is forced.
            for (let j = i; j < i + 3; j++) bits[j] ^= 1;
            count++;
        }
    }
    return bits.every(x => x === 1) ? count : -1;
}
