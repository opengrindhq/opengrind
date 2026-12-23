function maxTwoEvents(events) {
    const byStart = [...events].sort((a, b) => a[0] - b[0]);
    const n = byStart.length;
    const starts = byStart.map((e) => e[0]);

    // best[i] is the largest value among events i and later in the sorted list.
    const best = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const value = byStart[i][2];
        const later = best[i + 1];
        best[i] = Math.max(value, later);
    }

    let answer = best[0];
    for (let i = 0; i < n; i++) {
        const [, end, value] = byStart[i];
        // First event that starts strictly after this one ends.
        const nxt = firstStartAfter(starts, end);
        const later = best[nxt];
        const total = value + later;
        answer = Math.max(answer, total);
    }
    return answer;
}

function firstStartAfter(starts, end) {
    let lo = 0, hi = starts.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (starts[mid] <= end) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}
