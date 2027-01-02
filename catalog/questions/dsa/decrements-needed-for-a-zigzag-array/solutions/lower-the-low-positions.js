function movesToMakeZigzag(nums) {
    const n = nums.length;
    let best = Infinity;
    for (let lowStart = 0; lowStart <= 1; lowStart++) {
        let total = 0;
        for (let i = lowStart; i < n; i += 2) {
            const neighbours = [];
            if (i > 0) neighbours.push(nums[i - 1]);
            if (i + 1 < n) neighbours.push(nums[i + 1]);
            if (neighbours.length > 0) {
                const smaller = Math.min(...neighbours);
                const target = smaller - 1;
                const drop = Math.max(0, nums[i] - target);
                total += drop;
            }
        }
        best = Math.min(best, total);
    }
    return best;
}
