/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function subarrayAndXor(nums, k) {
    const n = nums.length;
    let result = 0;
    for (let bit = 0; bit < 30; bit++) {
        let run = 0;  // how many 1s in a row, in this place, end at the current number
        let total = 0;
        for (let end = 0; end < n; end++) {
            const x = nums[end];
            if ((x >> bit) & 1) {
                run++;
                const counted = Math.min(run, k);  // subarrays ending here whose AND has a 1 in this place
                total += counted;
            } else {
                run = 0;
            }
        }
        if (total % 2 === 1) result |= 1 << bit;
    }
    return result;
}
