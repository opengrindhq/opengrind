function medianSlidingWindow(nums, k) {
    const window = nums.slice(0, k).sort((a, b) => a - b);
    const out = [];
    const mid = Math.floor(k / 2);
    const other = mid - 1; // an even window has two middles
    for (let start = 0; start + k <= nums.length; start++) {
        const end = start + k - 1; // the window is start..end
        if (start > 0) {
            // The window moved one place: take out the number that left, put in the one that entered.
            const gone = nums[start - 1];
            const drop = firstAtLeast(window, gone);
            window.splice(drop, 1);
            const add = firstAtLeast(window, nums[end]);
            window.splice(add, 0, nums[end]);
        }
        const median = k % 2 === 1 ? window[mid] : (window[other] + window[mid]) / 2;
        out.push(median);
    }
    return out;
}

// Binary search: the first position whose number is at least `value`.
function firstAtLeast(window, value) {
    let low = 0;
    let high = window.length;
    while (low < high) {
        const middle = (low + high) >> 1;
        if (window[middle] < value) low = middle + 1;
        else high = middle;
    }
    return low;
}
