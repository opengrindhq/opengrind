function findRightInterval(intervals) {
    const n = intervals.length;
    // Sort the starts once, remembering which interval each one came from.
    const order = intervals.map((_, i) => i).sort((a, b) => intervals[a][0] - intervals[b][0]);
    const starts = order.map((k) => intervals[k][0]);
    const answer = new Array(n);
    for (let i = 0; i < n; i++) {
        const end = intervals[i][1];
        // Binary search for the first start at or after this end.
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const start = starts[mid];
            if (start < end) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        answer[i] = lo < n ? order[lo] : -1;
    }
    return answer;
}
