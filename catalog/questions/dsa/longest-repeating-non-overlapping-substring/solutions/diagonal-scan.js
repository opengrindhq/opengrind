function longestRepeatApart(s) {
    const n = s.length;
    let bestLen = 0, bestStart = 0;
    for (let d = 1; d < n; d++) {
        let run = 0;
        for (let i = 0; i < n - d; i++) {
            const j = i + d;
            if (s[i] === s[j]) {
                run++;
                const k = Math.min(run, d);  // longer copies, only d apart, would overlap
                if (k > bestLen) {
                    bestLen = k;
                    bestStart = i - k + 1;
                }
            } else {
                run = 0;
            }
        }
    }
    return bestLen > 0 ? s.substring(bestStart, bestStart + bestLen) : "-1";
}
