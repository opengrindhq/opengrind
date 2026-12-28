function sumOfPower(nums, k) {
    const MOD = 1000000007;
    // ways[s] counts the ways to pick a group that adds up to s, and a subsequence that holds the group.
    const ways = new Array(k + 1).fill(0);
    ways[0] = 1;
    for (const x of nums) {
        // High to low, so ways[rest] still holds the count from before this x.
        for (let s = k; s >= 0; s--) {
            const leftOut = 2 * ways[s]; // x is not in the group: it is in the subsequence, or in neither
            const rest = s - x; // what the group added up to before x joined it
            const taken = rest >= 0 ? ways[rest] : 0; // x is in the group, so it is in the subsequence too
            ways[s] = (leftOut + taken) % MOD;
        }
    }
    return ways[k];
}
