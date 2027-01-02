function incremovableSubarrayCount(nums) {
    const n = nums.length;
    let p = 1;
    while (p < n && nums[p - 1] < nums[p]) p++;
    let s = n - 1;
    while (s > 0 && nums[s - 1] < nums[s]) s--;
    let count = 0;
    for (let l = 0; l <= Math.min(p, n - 1); l++) {
        let found = 0;
        for (let r = l; r < n; r++) {
            if (r + 1 < s) continue;
            if (l === 0 || r === n - 1 || nums[l - 1] < nums[r + 1]) found++;
        }
        count += found;
    }
    return count;
}
