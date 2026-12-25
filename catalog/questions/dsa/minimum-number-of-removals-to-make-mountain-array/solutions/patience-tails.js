/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumMountainRemovals(nums) {
    const n = nums.length;
    const up = risingEndingAt(nums);
    const down = risingEndingAt(nums.slice().reverse()).reverse(); // read backwards, a fall is a climb
    let bestKept = 0;
    for (let top = 1; top < n - 1; top++) {
        if (up[top] >= 2 && down[top] >= 2) bestKept = Math.max(bestKept, up[top] + down[top] - 1);
    }
    return n - bestKept;
}

// tails[k] is the smallest value that ends a strictly rising run of length k + 1 so far.
function risingEndingAt(seq) {
    const tails = [];
    const lengths = [];
    for (const x of seq) {
        // Binary search for the first tail that isn't smaller than x.
        let lo = 0, hi = tails.length;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (tails[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        if (lo === tails.length) tails.push(x);
        else tails[lo] = x;
        lengths.push(lo + 1);
    }
    return lengths;
}
