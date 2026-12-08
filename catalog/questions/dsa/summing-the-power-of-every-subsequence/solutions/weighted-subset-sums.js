function sumOfPower(nums, k) {
    const MOD = 1000000007;
    const ways = new Array(k + 1).fill(0);
    ways[0] = 1;
    for (const x of nums) {
        for (let s = k; s >= 0; s--) {
            const taken = s >= x ? ways[s - x] : 0;
            ways[s] = (2 * ways[s] + taken) % MOD;
        }
    }
    return ways[k];
}
