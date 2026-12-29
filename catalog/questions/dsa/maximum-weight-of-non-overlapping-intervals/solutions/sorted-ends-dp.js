function maxWeight(intervals) {
    const items = intervals.slice().sort((a, b) => a[1] - b[1]);
    const n = items.length;
    const ends = items.map((it) => it[1]);
    // before[i]: how many intervals end before item i starts. They are the first ones in the sorted order.
    const before = items.map(([start]) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ends[mid] < start) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    });
    // best[j]: the most weight from the first j items, with the picks allowed so far.
    let best = new Array(n + 1).fill(0);
    for (let picks = 1; picks <= 4; picks++) {
        const cur = new Array(n + 1).fill(0);
        // take[i]: the most weight when item i is the last pick, so the others end before it starts.
        const take = items.map((it, i) => it[2] + best[before[i]]);
        for (let i = 0; i < n; i++) cur[i + 1] = Math.max(cur[i], take[i]);
        best = cur;
    }
    return best[n];
}
