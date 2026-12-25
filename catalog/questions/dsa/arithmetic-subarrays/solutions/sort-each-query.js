/**
 * @param {number[]} nums
 * @param {number[]} l
 * @param {number[]} r
 * @return {boolean[]}
 */
function checkArithmeticSubarrays(nums, l, r) {
    return l.map((lo, q) => {
        const part = nums.slice(lo, r[q] + 1).sort((a, b) => a - b);
        const first = part[1] - part[0];
        for (let i = 0; i + 1 < part.length; i++) {
            const left = part[i], right = part[i + 1];
            const gap = right - left;
            if (gap !== first) return false;
        }
        return true;
    });
}
