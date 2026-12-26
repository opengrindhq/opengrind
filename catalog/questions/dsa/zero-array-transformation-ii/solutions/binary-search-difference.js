/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number}
 */
function minZeroArray(nums, queries) {
    const n = nums.length;
    const q = queries.length;

    // The first index the first k queries can't bring to zero, or -1 when they can bring all of them.
    const findShort = (k) => {
        // diff holds only the changes: val appears at l and disappears just after r.
        const diff = new Array(n + 1).fill(0);
        for (let idx = 0; idx < k; idx++) {
            const [l, r, val] = queries[idx];
            const after = r + 1;
            diff[l] += val;
            diff[after] -= val;
        }
        // A running total turns the changes into cover[i], the most that index i can lose.
        let total = 0;
        const cover = [];
        for (let i = 0; i < n; i++) {
            total += diff[i];
            cover.push(total);
            if (cover[i] < nums[i]) return i;
        }
        return -1;
    };

    if (findShort(q) !== -1) return -1;
    // More queries never hurt, so the counts that work start at some point and run to the end.
    let lo = 0, hi = q;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const firstShort = findShort(mid);
        if (firstShort === -1) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
