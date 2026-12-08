function extremeMedians(nums, k) {
    const s = [...nums].sort((a, b) => a - b);
    const n = s.length;
    const m = Math.floor((k - 1) / 2);
    return [s[n - k + m], s[m]];
}
