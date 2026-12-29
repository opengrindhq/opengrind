function minSegmentEndSum(nums, targets) {
    const INF = Infinity;
    const n = nums.length;
    // before[i]: least total for the first i numbers, cut into the pieces handled so far
    let before = new Array(n + 1).fill(INF);
    before[0] = 0;
    for (const t of targets) {
        const after = new Array(n + 1).fill(INF);
        // for each AND value of nums[start..end], the least `before` over the starts that give it
        let leastByAnd = new Map();
        for (let end = 0; end < n; end++) {
            const x = nums[end];
            // every stored group takes in x, and a new piece may start at x
            const offers = [];
            for (const [value, least] of leastByAnd) offers.push([value & x, least]);
            if (before[end] < INF) offers.push([x, before[end]]);
            leastByAnd = new Map();
            for (const [value, least] of offers) {
                if (!leastByAnd.has(value) || least < leastByAnd.get(value)) leastByAnd.set(value, least);
            }
            // this piece ends at nums[end], and its value is that last number
            if (leastByAnd.has(t)) {
                const cheapest = leastByAnd.get(t);
                const total = cheapest + x;
                after[end + 1] = total;
            }
        }
        before = after;
    }
    return before[n] < INF ? before[n] : -1;
}
