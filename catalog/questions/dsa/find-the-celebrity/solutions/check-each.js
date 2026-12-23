/**
 * @param {number[][]} graph
 * @return {number}
 */
function findCelebrity(graph) {
    const n = graph.length;
    for (let c = 0; c < n; c++) {
        let passes = true;
        for (let i = 0; i < n; i++) {
            if (i === c) continue;
            const knows = graph[c][i];  // a celebrity knows nobody else
            const known = graph[i][c];  // everyone else knows a celebrity
            if (knows === 1 || known === 0) {
                passes = false;
                break;
            }
        }
        if (passes) return c;
    }
    return -1;
}
