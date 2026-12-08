function assignJobs(partners, jobs) {
    const hours = 24;
    const none = partners.length;
    // best[s][e]: lowest index of a partner who starts at or before s and ends at or after e.
    const best = [];
    for (let s = 0; s <= hours; s++) {
        best.push(new Array(hours + 2).fill(none));
    }
    partners.forEach(([start, end], i) => {
        best[start][end] = Math.min(best[start][end], i);
    });
    for (let s = 0; s <= hours; s++) {
        for (let e = hours; e >= 0; e--) {
            if (s > 0) best[s][e] = Math.min(best[s][e], best[s - 1][e]);
            best[s][e] = Math.min(best[s][e], best[s][e + 1]);
        }
    }
    return jobs.map(([s, e]) => (best[s][e] < none ? best[s][e] : -1));
}
