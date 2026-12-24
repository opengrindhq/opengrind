/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countStrongComponents(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) adj[a].push(b);

    function reachableFrom(start) {
        const seen = new Array(n).fill(false);
        seen[start] = true;
        const stack = [start];
        while (stack.length > 0) {
            const v = stack.pop();
            for (const to of adj[v]) {
                if (!seen[to]) {
                    seen[to] = true;
                    stack.push(to);
                }
            }
        }
        return seen;
    }

    const reach = [];
    for (let v = 0; v < n; v++) reach.push(reachableFrom(v));
    const group = new Array(n).fill(-1);
    let count = 0;
    for (let v = 0; v < n; v++) {
        if (group[v] !== -1) continue;
        count++;
        const members = [];
        for (let u = 0; u < n; u++) {
            if (group[u] === -1 && reach[v][u] && reach[u][v]) {
                group[u] = count;
                members.push(u);
            }
        }
    }
    return count;
}
