/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number}
 */
function minZeroArray(nums, queries) {
    const n = nums.length;
    if (nums.every((x) => x === 0)) return 0;

    // cover[i] is the most that index i can lose with the queries applied so far.
    const cover = new Array(n).fill(0);
    for (let k = 1; k <= queries.length; k++) {
        const [l, r, val] = queries[k - 1];
        for (let i = l; i <= r; i++) cover[i] += val;
        // The first index that can't reach zero yet, or -1 when every index can.
        let firstShort = -1;
        for (let i = 0; i < n; i++) {
            if (cover[i] < nums[i]) {
                firstShort = i;
                break;
            }
        }
        if (firstShort === -1) return k;
    }
    return -1;
}
