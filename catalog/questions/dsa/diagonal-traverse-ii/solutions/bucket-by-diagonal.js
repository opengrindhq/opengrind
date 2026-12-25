/**
 * @param {number[][]} nums
 * @return {number[]}
 */
function findDiagonalOrder(nums) {
    const buckets = [];
    for (let i = 0; i < nums.length; i++) {
        for (let j = 0; j < nums[i].length; j++) {
            const value = nums[i][j];
            const d = i + j;
            if (d === buckets.length) {
                buckets.push([]);
            }
            buckets[d].push(value);
        }
    }
    const out = [];
    for (const bucket of buckets) {
        for (let k = bucket.length - 1; k >= 0; k--) {
            out.push(bucket[k]);
        }
    }
    return out;
}
