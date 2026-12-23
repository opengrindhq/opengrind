/**
 * @param {number[][]} graph
 * @return {number}
 */
function findCelebrity(graph) {
    const n = graph.length;
    let cand = 0;
    for (let i = 1; i < n; i++) {
        const knows = graph[cand][i];
        if (knows === 1) cand = i;  // the old candidate knows someone, so it is out
        // otherwise the candidate does not know i, so i is out
    }
    for (let i = 0; i < n; i++) {
        if (i === cand) continue;
        const knows = graph[cand][i];  // must be 0
        const known = graph[i][cand];  // must be 1
        if (knows === 1 || known === 0) return -1;
    }
    return cand;
}
