function fuseRankings(rankings, k) {
    const scores = new Map();
    for (const ranking of rankings) {
        ranking.forEach((doc, i) => {
            scores.set(doc, (scores.get(doc) || 0) + 1 / (k + i + 1));
        });
    }
    return [...scores.keys()].sort((a, b) => {
        if (scores.get(a) !== scores.get(b)) return scores.get(b) - scores.get(a);
        return a < b ? -1 : a > b ? 1 : 0;
    });
}
