/**
 * @param {number} n
 * @param {number[][]} relations
 * @return {number}
 */
function minimumSemesters(n, relations) {
    const graph = Array.from({length: n + 1}, () => []);
    const indegree = new Array(n + 1).fill(0);
    for (const [a, b] of relations) {
        graph[a].push(b);
        indegree[b]++;
    }
    let ready = [];
    for (let c = 1; c <= n; c++) {
        if (indegree[c] === 0) ready.push(c);
    }
    let semesters = 0, taken = 0;
    while (ready.length > 0) {
        semesters++;
        const nextReady = [];
        for (const c of ready) {
            taken++;
            for (const d of graph[c]) {
                indegree[d]--;
                if (indegree[d] === 0) nextReady.push(d);
            }
        }
        ready = nextReady;
    }
    return taken === n ? semesters : -1;
}
