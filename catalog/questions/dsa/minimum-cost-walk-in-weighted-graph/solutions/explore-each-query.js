/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number[][]} query
 * @return {number[]}
 */
function minimumCost(n, edges, query) {
    // Every weight is below 2^17, so ANDing a weight into 17 set bits gives that weight.
    const allBits = (1 << 17) - 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const answers = [];
    for (const [s, t] of query) {
        // Find everything reachable from s, again for each query.
        const seen = new Array(n).fill(false);
        seen[s] = true;
        const stack = [s];
        while (stack.length > 0) {
            const x = stack.pop();
            for (const y of adj[x]) {
                if (!seen[y]) {
                    seen[y] = true;
                    stack.push(y);
                }
            }
        }
        if (!seen[t]) {
            answers.push(-1);
            continue;
        }
        // A walk can use every link in the reachable piece, and each one can only clear bits.
        let cost = allBits;
        for (const [u, , w] of edges) {
            if (seen[u]) cost &= w;
        }
        answers.push(cost);
    }
    return answers;
}
