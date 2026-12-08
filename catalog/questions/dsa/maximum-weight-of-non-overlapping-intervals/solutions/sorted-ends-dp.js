function maxWeight(intervals) {
    const items = intervals.slice().sort((a, b) => a[1] - b[1]);
    const n = items.length;
    const ends = items.map((it) => it[1]);
    // previous[i] counts the intervals that end before interval i starts.
    const previous = items.map((it) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ends[mid] < it[0]) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    });
    // best[j] is the most weight from at most `picks` entries among the first j sorted intervals.
    let best = new Array(n + 1).fill(0);
    for (let round = 0; round < 4; round++) {
        const cur = new Array(n + 1).fill(0);
        for (let i = 0; i < n; i++) {
            cur[i + 1] = Math.max(cur[i], items[i][2] + best[previous[i]]);
        }
        best = cur;
    }
    return best[n];
}
