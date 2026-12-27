function fuseRankings(rankings, k) {
    const scores = new Map();
    for (const ranking of rankings) {
        let rank = 0;
        for (const doc of ranking) {
            rank++;
            const weight = 1 / (k + rank);
            const before = scores.get(doc) || 0;
            scores.set(doc, before + weight);
        }
    }
    const ranked = [...scores.keys()].sort((a, b) => {
        if (scores.get(a) !== scores.get(b)) return scores.get(b) - scores.get(a);
        return a < b ? -1 : a > b ? 1 : 0;
    });
    return ranked;
}
