/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumMountainRemovals(nums) {
    const n = nums.length;
    const up = risingEndingAt(nums);
    const fromRight = risingEndingAt(nums.slice().reverse());
    let bestKept = 0;
    for (let top = 1; top < n - 1; top++) {
        const down = fromRight[n - 1 - top];
        if (up[top] >= 2 && down >= 2) bestKept = Math.max(bestKept, up[top] + down - 1);
    }
    return n - bestKept;
}

// tails[k] is the smallest value that ends a strictly rising run of length k + 1 so far.
function risingEndingAt(seq) {
    const tails = [];
    const lengths = [];
    for (const x of seq) {
        let lo = 0, hi = tails.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tails[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        tails[lo] = x;
        lengths.push(lo + 1);
    }
    return lengths;
}
