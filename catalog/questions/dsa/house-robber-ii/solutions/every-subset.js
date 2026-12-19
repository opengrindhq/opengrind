function rob(nums) {
    const n = nums.length;
    let best = 0;
    for (let mask = 0; mask < (1 << n); mask++) {
        let ok = true;
        let total = 0;
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) {
                if (n > 1 && ((mask >> ((i + 1) % n)) & 1)) {
                    ok = false;
                    break;
                }
                total += nums[i];
            }
        }
        if (ok) {
            best = Math.max(best, total);
        }
    }
    return best;
}
