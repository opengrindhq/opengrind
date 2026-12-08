/**
 * @param {number[][]} graph
 * @return {number}
 */
function findCelebrity(graph) {
    const n = graph.length;
    let cand = 0;
    for (let i = 1; i < n; i++) {
        if (graph[cand][i] === 1) cand = i;
    }
    for (let i = 0; i < n; i++) {
        if (i !== cand && (graph[cand][i] === 1 || graph[i][cand] === 0)) return -1;
    }
    return cand;
}
