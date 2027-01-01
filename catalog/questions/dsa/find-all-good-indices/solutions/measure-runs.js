function goodIndices(nums, k) {
    const n = nums.length;
    // dec[p]: length of the non-increasing run that ends at position p.
    // inc[p]: length of the non-decreasing run that starts at position p.
    const dec = new Array(n).fill(1), inc = new Array(n).fill(1);
    for (let p = 1; p < n; p++) {
        const q = p - 1;
        if (nums[q] >= nums[p]) dec[p] = dec[q] + 1;
    }
    for (let p = n - 2; p >= 0; p--) {
        const q = p + 1;
        if (nums[p] <= nums[q]) inc[p] = inc[q] + 1;
    }
    const out = [];
    for (let i = k; i < n - k; i++) {
        const before = dec[i - 1], after = inc[i + 1];
        if (before >= k && after >= k) out.push(i);
    }
    return out;
}
