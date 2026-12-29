function minSegmentEndSum(nums, targets) {
    const INF = Infinity;
    const n = nums.length;
    // before[i]: least total for the first i numbers, cut into the pieces handled so far
    let before = new Array(n + 1).fill(INF);
    before[0] = 0;
    for (const t of targets) {
        const after = new Array(n + 1).fill(INF);
        const ands = []; // ands[start]: the AND of nums[start..end]
        for (let end = 0; end < n; end++) {
            const x = nums[end];
            ands.push(x);
            let cheapest = INF;
            for (let start = 0; start <= end; start++) {
                ands[start] &= x;
                if (ands[start] === t) cheapest = Math.min(cheapest, before[start]);
            }
            // this piece ends at nums[end], so it is worth x
            const total = cheapest + x;
            after[end + 1] = total;
        }
        before = after;
    }
    return before[n] < INF ? before[n] : -1;
}
