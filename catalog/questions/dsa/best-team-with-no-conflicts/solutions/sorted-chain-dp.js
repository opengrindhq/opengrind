function bestTeamScore(scores, ages) {
    const n = scores.length;
    const order = [...Array(n).keys()].sort((a, b) => ages[a] - ages[b] || scores[a] - scores[b]);
    const best = new Array(n).fill(0);
    let answer = 0;
    for (let pos = 0; pos < n; pos++) {
        const i = order[pos];
        const score = scores[i];
        let top = 0;
        for (let prev = 0; prev < pos; prev++) {
            const j = order[prev];
            // The last player so far has the highest score, so not falling below it means no clash at all.
            if (scores[j] <= score) top = Math.max(top, best[prev]);
        }
        best[pos] = score + top;
        answer = Math.max(answer, best[pos]);
    }
    return answer;
}
