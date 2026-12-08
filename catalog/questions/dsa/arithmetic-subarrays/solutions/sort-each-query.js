/**
 * @param {number[]} nums
 * @param {number[]} l
 * @param {number[]} r
 * @return {boolean[]}
 */
function checkArithmeticSubarrays(nums, l, r) {
    return l.map((lo, q) => {
        const part = nums.slice(lo, r[q] + 1).sort((a, b) => a - b);
        const gap = part[1] - part[0];
        for (let i = 0; i + 1 < part.length; i++) {
            if (part[i + 1] - part[i] !== gap) return false;
        }
        return true;
    });
}
