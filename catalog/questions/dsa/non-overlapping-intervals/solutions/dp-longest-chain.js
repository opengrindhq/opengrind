function eraseOverlapIntervals(intervals) {
    const ordered = [...intervals].sort((a, b) => a[1] - b[1]);
    // best[i]: the most intervals that can stay when ordered[i] is the last of them.
    const best = new Array(ordered.length).fill(0);
    let longest = 0;
    for (let i = 0; i < ordered.length; i++) {
        const start = ordered[i][0];
        let before = 0;  // the longest chain that finishes by this start
        for (let j = 0; j < i; j++) {
            if (ordered[j][1] <= start) {
                before = Math.max(before, best[j]);
            }
        }
        best[i] = before + 1;
        longest = Math.max(longest, best[i]);
    }
    const removed = ordered.length - longest;
    return removed;
}
