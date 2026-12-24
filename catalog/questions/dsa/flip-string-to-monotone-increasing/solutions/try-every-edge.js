function minFlipsMonoIncr(s) {
    const n = s.length;
    let best = n;
    for (let edge = 0; edge <= n; edge++) {
        // Every 1 before the edge flips to 0, and every 0 from the edge on flips to 1.
        let onesBefore = 0;
        let zerosAfter = 0;
        for (let i = 0; i < n; i++) {
            if (i < edge && s[i] === "1") {
                onesBefore++;
            }
            if (i >= edge && s[i] === "0") {
                zerosAfter++;
            }
        }
        const cost = onesBefore + zerosAfter;
        best = Math.min(best, cost);
    }
    return best;
}
