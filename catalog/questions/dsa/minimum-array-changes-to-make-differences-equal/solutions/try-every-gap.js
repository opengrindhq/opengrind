function minChanges(nums, k) {
    const n = nums.length;
    const pairs = Math.floor(n / 2);
    const gaps = [];
    const reaches = [];
    for (let i = 0; i < pairs; i++) {
        const low = Math.min(nums[i], nums[n - 1 - i]);
        const high = Math.max(nums[i], nums[n - 1 - i]);
        const gap = high - low;
        const keepHigh = high;    // keep the high value: the other can drop to 0, the widest gap this way
        const keepLow = k - low;  // keep the low value: the other can rise to k
        const reach = Math.max(keepHigh, keepLow);  // one change makes any gap from 0 up to this
        gaps.push(gap);
        reaches.push(reach);
    }
    let best = 2 * pairs;
    for (let x = 0; x <= k; x++) {
        let total = 0;
        for (let i = 0; i < pairs; i++) {
            // A pair costs 0 when its gap is x already, 1 when one change can make x, and 2 otherwise.
            total += gaps[i] === x ? 0 : x <= reaches[i] ? 1 : 2;
        }
        best = Math.min(best, total);
    }
    return best;
}
