function specialArray(nums) {
    const n = nums.length;
    for (let x = n; x >= 0; x--) {
        let reached = 0;  // values at least x
        for (const v of nums) {
            if (v >= x) reached++;
        }
        if (reached === x) return x;
    }
    return -1;
}
