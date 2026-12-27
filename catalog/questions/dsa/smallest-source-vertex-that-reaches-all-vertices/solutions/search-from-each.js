/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function smallestSourceVertex(n, edges) {
    const out = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        out[u].push(v);
    }
    for (let start = 0; start < n; start++) {
        const seen = new Array(n).fill(false);
        seen[start] = true;
        const todo = [start];
        let count = 1;
        while (todo.length > 0) {
            const u = todo.pop();
            for (const w of out[u]) {
                if (!seen[w]) {
                    seen[w] = true;
                    count++;
                    todo.push(w);
                }
            }
        }
        if (count === n) return start;
    }
    return -1;
}
