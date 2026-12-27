function fuseRankings(rankings, k) {
    const docs = [...new Set(rankings.flat())];
    const scores = new Map();
    for (const doc of docs) {
        let total = 0;
        for (const ranking of rankings) {
            let weight = 0; // a document missing from this list adds nothing
            const rank = ranking.indexOf(doc) + 1;
            if (rank > 0) weight = 1 / (k + rank);
            total += weight;
        }
        scores.set(doc, total);
    }
    const ranked = docs.sort((a, b) => {
        if (scores.get(a) !== scores.get(b)) return scores.get(b) - scores.get(a);
        return a < b ? -1 : a > b ? 1 : 0;
    });
    return ranked;
}
