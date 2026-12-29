function minMoves(nums, x, k) {
    const n = nums.length;
    // cost[start]: the fewest moves that make the block starting there equal.
    const cost = [];
    for (let start = 0; start + x <= n; start++) {
        const block = nums.slice(start, start + x).sort((a, b) => a - b);
        const median = block[(x - 1) >> 1];
        let moves = 0;
        for (const v of block) moves += Math.abs(v - median);
        cost.push(moves);
    }

    // best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
    let best = new Array(n + 1).fill(0);
    for (let used = 1; used <= k; used++) {
        const cur = new Array(n + 1).fill(Infinity);
        for (let end = x; end <= n; end++) {
            const first = end - x;         // the newest block covers first..end - 1
            const before = best[first];    // the other blocks fit in front of it
            const take = before + cost[first];
            const skip = cur[end - 1];     // number end - 1 is in no block
            cur[end] = Math.min(take, skip);
        }
        best = cur;
    }
    return best[n];
}
