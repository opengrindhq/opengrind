function countWays(nums) {
    const n = nums.length;
    const freq = new Array(n + 1).fill(0);
    for (const x of nums) {
        freq[x]++;
    }
    let ways = 0, below = 0;
    for (let k = 0; k <= n; k++) {
        if (freq[k] === 0 && below === k) {
            ways++;
        }
        below += freq[k];
    }
    return ways;
}
