function countZerosBetweenOnes(nums, queries) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    const nextOne = new Array(n + 1).fill(n);
    const prevOne = new Array(n).fill(-1);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
    for (let i = n - 1; i >= 0; i--) nextOne[i] = nums[i] === 1 ? i : nextOne[i + 1];
    let last = -1;
    for (let i = 0; i < n; i++) {
        if (nums[i] === 1) last = i;
        prevOne[i] = last;
    }
    return queries.map(([l, r]) => {
        const first = nextOne[l];
        if (first > r) return 0;
        const lastOne = prevOne[r];
        const ones = prefix[lastOne + 1] - prefix[first];
        return (lastOne - first + 1) - ones;
    });
}
