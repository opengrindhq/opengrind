function bestTeamScore(scores, ages) {
    const n = scores.length;
    const order = [...Array(n).keys()].sort((a, b) => ages[a] - ages[b] || scores[a] - scores[b]);
    const best = new Array(n).fill(0);
    let answer = 0;
    for (let p = 0; p < n; p++) {
        const i = order[p];
        let top = 0;
        for (let q = 0; q < p; q++) {
            const j = order[q];
            if (scores[j] <= scores[i]) top = Math.max(top, best[q]);
        }
        best[p] = scores[i] + top;
        answer = Math.max(answer, best[p]);
    }
    return answer;
}
