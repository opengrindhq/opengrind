/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} multiplier
 * @return {number[]}
 */
function getFinalState(nums, k, multiplier) {
    const res = [...nums];
    for (let op = 0; op < k; op++) {
        let min_idx = 0;
        for (let i = 1; i < res.length; i++) {
            if (res[i] < res[min_idx]) {  // strictly smaller, so a tie keeps the earlier index
                min_idx = i;
            }
        }
        res[min_idx] *= multiplier;
    }
    return res;
}
