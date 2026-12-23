function medianSlidingWindow(nums, k) {
    const out = [];
    const mid = Math.floor(k / 2);
    const other = mid - 1; // an even window has two middles
    for (let start = 0; start + k <= nums.length; start++) {
        const end = start + k - 1; // the window is start..end
        const window = nums.slice(start, end + 1).sort((a, b) => a - b);
        const median = k % 2 === 1 ? window[mid] : (window[other] + window[mid]) / 2;
        out.push(median);
    }
    return out;
}
