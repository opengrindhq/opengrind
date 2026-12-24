/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function findSmallestSetOfVertices(n, edges) {
    const parents = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) parents[b].push(a);
    const starts = [];
    for (let v = 0; v < n; v++) {
        // Walk backwards from v over every node that leads into it.
        const seen = new Set([v]);
        const stack = [v];
        while (stack.length > 0) {
            const w = stack.pop();
            for (const p of parents[w]) {
                if (!seen.has(p)) {
                    seen.add(p);
                    stack.push(p);
                }
            }
        }
        const others = seen.size - 1;
        if (others === 0) starts.push(v);
    }
    return starts;
}
