function minOperations(s) {
    const n = s.length;
    const best = new Array(n + 1).fill(0);  // best[k]: the fewest moves that build the first k letters
    for (let length = 1; length <= n; length++) {
        const appended = best[length - 1] + 1;
        best[length] = appended;
        const half = Math.floor(length / 2);
        const extra = length % 2;  // 1 when the length is odd
        let same = 0;
        if (extra === 0) {
            // Read both halves together, up to the first letter that differs.
            while (same < half && s[same] === s[half + same]) same++;
            if (same === half) {
                const doubled = best[half] + 1;
                best[length] = Math.min(appended, doubled);
            }
        }
    }
    return best[n];
}
