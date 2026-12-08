function minSegmentEndSum(nums, targets) {
    const INF = Infinity;
    const n = nums.length;
    let before = new Array(n + 1).fill(INF);
    before[0] = 0;
    for (const t of targets) {
        const after = new Array(n + 1).fill(INF);
        let leastByAnd = new Map();
        for (let i = 0; i < n; i++) {
            const x = nums[i];
            const extended = new Map();
            const offer = (key, least) => {
                if (!extended.has(key) || least < extended.get(key)) extended.set(key, least);
            };
            for (const [value, least] of leastByAnd) offer(value & x, least);
            if (before[i] < INF) offer(x, before[i]);
            leastByAnd = extended;
            if (leastByAnd.has(t)) after[i + 1] = leastByAnd.get(t) + x;
        }
        before = after;
    }
    return before[n] < INF ? before[n] : -1;
}
