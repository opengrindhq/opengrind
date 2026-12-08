function maxScore(a, b) {
    const best = [0, null, null, null, null];
    for (const y of b) {
        for (let k = 4; k >= 1; k--) {
            if (best[k - 1] !== null) {
                const cand = best[k - 1] + a[k - 1] * y;
                if (best[k] === null || cand > best[k]) best[k] = cand;
            }
        }
    }
    return best[4];
}
