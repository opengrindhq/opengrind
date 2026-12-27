/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function smallestSourceVertex(n, edges) {
    const out = Array.from({length: n}, () => []);
    const back = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        out[u].push(v);
        back[v].push(u);
    }

    // One depth-first pass over every vertex, written without recursion. The last vertex to finish is the candidate.
    const seen = new Array(n).fill(false);
    const nxt = new Array(n).fill(0);
    let last = 0;
    for (let root = 0; root < n; root++) {
        if (seen[root]) continue;
        seen[root] = true;
        const stack = [root];
        while (stack.length > 0) {
            const u = stack[stack.length - 1];
            if (nxt[u] < out[u].length) {
                const w = out[u][nxt[u]++];
                if (!seen[w]) {
                    seen[w] = true;
                    stack.push(w);
                }
            } else {
                stack.pop();
                last = u;
            }
        }
    }

    const reach = (start, adj) => {
        const mark = new Array(n).fill(false);
        mark[start] = true;
        const todo = [start];
        while (todo.length > 0) {
            const u = todo.pop();
            for (const w of adj[u]) {
                if (!mark[w]) {
                    mark[w] = true;
                    todo.push(w);
                }
            }
        }
        return mark;
    };

    const forward = reach(last, out);
    if (!forward.every(Boolean)) return -1;
    // Every vertex that reaches the candidate also reaches everything, so the smallest one is the answer.
    const canReach = reach(last, back);
    const smallest = canReach.indexOf(true);
    return smallest;
}
