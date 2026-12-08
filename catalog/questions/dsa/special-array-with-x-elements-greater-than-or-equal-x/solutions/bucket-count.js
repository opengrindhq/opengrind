function specialArray(nums) {
    const n = nums.length;
    // Tally each value, folding anything above n into the last slot.
    const bucket = new Array(n + 1).fill(0);
    for (const v of nums) bucket[Math.min(v, n)]++;
    let atLeast = 0;
    // Walk x down from n, keeping a running count of values at least x.
    for (let x = n; x >= 0; x--) {
        atLeast += bucket[x];
        if (atLeast === x) return x;
    }
    return -1;
}
