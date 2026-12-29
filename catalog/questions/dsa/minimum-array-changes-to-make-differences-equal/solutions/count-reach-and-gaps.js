function minChanges(nums, k) {
    const n = nums.length;
    const pairs = Math.floor(n / 2);
    // reachCount[r]: pairs whose reach is r, the widest gap one change can make. gapCount[g]: pairs already at gap g.
    const reachCount = new Array(k + 1).fill(0);
    const gapCount = new Array(k + 1).fill(0);
    for (let i = 0; i < pairs; i++) {
        const low = Math.min(nums[i], nums[n - 1 - i]);
        const high = Math.max(nums[i], nums[n - 1 - i]);
        const gap = high - low;
        // Keep the high value and drop the other to 0, or keep the low value and raise the other to k.
        const reach = Math.max(high, k - low);
        reachCount[reach]++;
        gapCount[gap]++;
    }
    const most = 2 * pairs;  // two changes for every pair
    let best = most;
    let reachable = 0;  // pairs whose reach is x or more, counted down from k
    for (let x = k; x >= 0; x--) {
        reachable += reachCount[x];
        // A pair that can reach x saves one change, and a pair already at x saves one more.
        const cost = most - reachable - gapCount[x];
        best = Math.min(best, cost);
    }
    return best;
}
