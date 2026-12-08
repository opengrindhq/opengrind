function minChanges(nums, k) {
    const n = nums.length;
    const pairs = Math.floor(n / 2);
    const reachCount = new Array(k + 1).fill(0);
    const gapCount = new Array(k + 1).fill(0);
    for (let i = 0; i < pairs; i++) {
        const low = Math.min(nums[i], nums[n - 1 - i]);
        const high = Math.max(nums[i], nums[n - 1 - i]);
        reachCount[Math.max(high, k - low)]++;
        gapCount[high - low]++;
    }
    let best = 2 * pairs;
    let reachable = 0;
    for (let x = k; x >= 0; x--) {
        reachable += reachCount[x];
        best = Math.min(best, 2 * pairs - reachable - gapCount[x]);
    }
    return best;
}
