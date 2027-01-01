function goodIndices(nums, k) {
    const n = nums.length;
    // dec[end]: length of the non-increasing run that ends at position end.
    // inc[start]: length of the non-decreasing run that starts at position start.
    const dec = new Array(n).fill(1), inc = new Array(n).fill(1);
    for (let end = 1; end < n; end++) {
        const prev = end - 1;
        if (nums[prev] >= nums[end]) dec[end] = dec[prev] + 1;
    }
    for (let start = n - 2; start >= 0; start--) {
        const nxt = start + 1;
        if (nums[start] <= nums[nxt]) inc[start] = inc[nxt] + 1;
    }
    const out = [];
    for (let i = k; i < n - k; i++) {
        const before = dec[i - 1], after = inc[i + 1];
        if (before >= k && after >= k) out.push(i);
    }
    return out;
}
