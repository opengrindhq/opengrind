function maxTwoEvents(events) {
    const sorted = [...events].sort((a, b) => a[0] - b[0]);
    const n = sorted.length;
    const starts = sorted.map((e) => e[0]);

    // best[i] is the largest value among events i and later in the sorted list.
    const best = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) best[i] = Math.max(best[i + 1], sorted[i][2]);

    let answer = best[0];
    for (const [, end, value] of sorted) {
        // First event that starts strictly after this one ends.
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (starts[mid] <= end) lo = mid + 1;
            else hi = mid;
        }
        answer = Math.max(answer, value + best[lo]);
    }
    return answer;
}
