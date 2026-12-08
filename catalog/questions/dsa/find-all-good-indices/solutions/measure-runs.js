function goodIndices(nums, k) {
    const n = nums.length;
    const dec = new Array(n).fill(1), inc = new Array(n).fill(1);
    for (let p = 1; p < n; p++) {
        if (nums[p - 1] >= nums[p]) dec[p] = dec[p - 1] + 1;
    }
    for (let p = n - 2; p >= 0; p--) {
        if (nums[p] <= nums[p + 1]) inc[p] = inc[p + 1] + 1;
    }
    const out = [];
    for (let i = k; i < n - k; i++) {
        if (dec[i - 1] >= k && inc[i + 1] >= k) out.push(i);
    }
    return out;
}
