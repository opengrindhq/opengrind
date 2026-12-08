/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minimumSubarrayLength(nums, k) {
    const bitCount = new Array(31).fill(0);
    let best = -1, left = 0;
    for (let right = 0; right < nums.length; right++) {
        for (let b = 0; b < 31; b++) {
            if ((nums[right] >> b) & 1) {
                bitCount[b]++;
            }
        }
        while (left <= right) {
            let value = 0;
            for (let b = 0; b < 31; b++) {
                if (bitCount[b] > 0) {
                    value |= 1 << b;
                }
            }
            if (value < k) {
                break;
            }
            const length = right - left + 1;
            if (best === -1 || length < best) {
                best = length;
            }
            for (let b = 0; b < 31; b++) {
                if ((nums[left] >> b) & 1) {
                    bitCount[b]--;
                }
            }
            left++;
        }
    }
    return best;
}
