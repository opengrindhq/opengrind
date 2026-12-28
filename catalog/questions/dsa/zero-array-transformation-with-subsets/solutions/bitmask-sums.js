/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number}
 */
function minZeroArray(nums, queries) {
    const n = nums.length;
    // reach[j] has bit s set when some choice of queries so far lowers position j by exactly s.
    const reach = new Array(n).fill(1n);
    const limit = nums.map((v) => (1n << BigInt(v + 1)) - 1n);
    const done = () => nums.every((v, j) => ((reach[j] >> BigInt(v)) & 1n) === 1n);
    if (done()) return 0;
    for (let k = 0; k < queries.length; k++) {
        const [left, right, val] = queries[k];
        for (let j = left; j <= right; j++) {
            const skip = reach[j];
            const take = reach[j] << BigInt(val);
            reach[j] = (skip | take) & limit[j];
        }
        if (done()) return k + 1;
    }
    return -1;
}
