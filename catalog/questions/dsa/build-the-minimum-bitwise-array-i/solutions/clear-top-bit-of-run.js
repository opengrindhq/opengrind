/**
 * @param {number[]} nums
 * @return {number[]}
 */
function minBitwiseArray(nums) {
    const ans = [];
    for (const p of nums) {
        if (p % 2 === 0) {
            ans.push(-1);
            continue;
        }
        // The first zero bit of p sits just above its run of ones at the end.
        let bit = 1;
        while (p & bit) {
            bit <<= 1;
        }
        ans.push(p - (bit >> 1));
    }
    return ans;
}
