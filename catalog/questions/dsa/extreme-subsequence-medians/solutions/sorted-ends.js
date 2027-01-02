function extremeMedians(nums, k) {
    const s = [...nums].sort((a, b) => a - b);
    const n = s.length;
    const below = Math.floor((k - 1) / 2); // how many chosen values come before the median
    const above = k - 1 - below; // how many come after it
    const smallest = s[below];
    const largest = s[n - 1 - above];
    return [largest, smallest];
}
