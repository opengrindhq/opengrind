function minTaps(n, ranges) {
    // best[s] is the furthest end, clamped to the garden, of any tap whose stretch starts at s.
    const best = new Array(n + 1).fill(0);
    for (let j = 0; j <= n; j++) {
        const start = Math.max(0, j - ranges[j]);
        const end = Math.min(n, j + ranges[j]);
        best[start] = Math.max(best[start], end);
    }
    let taps = 0, covered = 0, far = 0, i = 0;
    while (covered < n) {
        while (i <= covered) {
            far = Math.max(far, best[i]);
            i++;
        }
        if (far <= covered) return -1;
        taps++;
        covered = far;
    }
    return taps;
}
