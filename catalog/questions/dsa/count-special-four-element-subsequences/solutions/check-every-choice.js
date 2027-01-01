function numberOfSubsequences(nums) {
    const n = nums.length;
    let count = 0;
    for (let p = 0; p < n; p++) {
        for (let q = p + 2; q < n; q++) {
            for (let r = q + 2; r < n; r++) {
                for (let s = r + 2; s < n; s++) {
                    const outer = nums[p] * nums[r];
                    const inner = nums[q] * nums[s];
                    if (outer === inner) {
                        count++;
                    }
                }
            }
        }
    }
    return count;
}
