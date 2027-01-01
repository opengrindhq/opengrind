function countPairs(nums) {
    let total = 0;
    const n = nums.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const x = nums[i], y = nums[j];
            const near = Math.min(Math.abs(x - y), Math.abs(x + y));
            const far = Math.max(Math.abs(x - y), Math.abs(x + y));
            const smaller = Math.min(Math.abs(x), Math.abs(y));
            const larger = Math.max(Math.abs(x), Math.abs(y));
            if (near <= smaller && far >= larger) total++;
        }
    }
    return total;
}
