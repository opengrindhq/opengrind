function extremeMedians(nums, k) {
    const s = [...nums].sort((a, b) => a - b);
    const n = s.length;
    const below = Math.floor((k - 1) / 2); // how many chosen values come before the median
    const above = k - 1 - below; // how many come after it
    const possible = []; // the values that can be a median, smallest first
    for (let p = 0; p < n; p++) {
        const before = p;
        const after = n - 1 - p;
        if (before >= below && after >= above) possible.push(s[p]);
    }
    return [possible[possible.length - 1], possible[0]];
}
