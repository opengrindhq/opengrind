/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function subarrayAndXor(nums, k) {
    let result = 0;
    for (let bit = 0; bit < 30; bit++) {
        let run = 0, total = 0;
        for (const x of nums) {
            if ((x >> bit) & 1) {
                run++;
                total += Math.min(run, k);
            } else {
                run = 0;
            }
        }
        if (total % 2 === 1) result |= 1 << bit;
    }
    return result;
}
