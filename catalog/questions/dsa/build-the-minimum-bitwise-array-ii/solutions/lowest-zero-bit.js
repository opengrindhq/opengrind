/**
 * @param {number[]} nums
 * @return {number[]}
 */
function minBitwiseArray(nums) {
    return nums.map((p) => {
        // t is the lowest bit of p that is off. The answer clears the bit just below it.
        let t = 0;
        while ((p >> t) & 1) t++;
        return t === 0 ? -1 : p ^ (1 << (t - 1));
    });
}
