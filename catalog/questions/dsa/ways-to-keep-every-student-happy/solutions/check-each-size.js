function countWays(nums) {
    const n = nums.length;
    let ways = 0;
    for (let k = 0; k <= n; k++) {
        let below = 0;  // students who must be picked
        let equal = 0;  // students who can't be happy at this size
        for (const x of nums) {
            if (x < k) below++;
            if (x === k) equal++;
        }
        if (equal === 0 && below === k) {
            ways++;
        }
    }
    return ways;
}
