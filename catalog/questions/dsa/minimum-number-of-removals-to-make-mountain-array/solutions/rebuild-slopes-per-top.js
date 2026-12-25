/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumMountainRemovals(nums) {
    const n = nums.length;
    const reversedNums = nums.slice().reverse();
    let bestKept = 0;
    for (let top = 1; top < n - 1; top++) {
        const climbs = risingEndingAt(nums, top); // worked out again for every top
        const falls = risingEndingAt(reversedNums, n - 1 - top);
        const up = climbs[top];
        const down = falls[n - 1 - top];
        if (up >= 2 && down >= 2) bestKept = Math.max(bestKept, up + down - 1);
    }
    return n - bestKept;
}

// The longest strictly rising run ending at each position up to end, by comparing pairs.
function risingEndingAt(seq, end) {
    const lengths = new Array(end + 1).fill(1);
    for (let i = 0; i <= end; i++) {
        for (let j = 0; j < i; j++) {
            if (seq[j] < seq[i]) lengths[i] = Math.max(lengths[i], lengths[j] + 1);
        }
    }
    return lengths;
}
