function countGoodPartitions(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    const left = new Set();
    let ways = 1;
    for (let i = 0; i < n - 1; i++) {  // the gap just after position i
        left.add(nums[i]);
        let twin = 0;  // a value found on both sides; 0 means none, since values start at 1
        for (let j = i + 1; j < n; j++) {
            if (left.has(nums[j])) {
                twin = nums[j];
                break;
            }
        }
        if (twin === 0) ways = (ways * 2) % MOD;
    }
    return ways;
}
