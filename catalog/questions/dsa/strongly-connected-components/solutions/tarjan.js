/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countStrongComponents(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) adj[a].push(b);
    const index = new Array(n).fill(-1);
    const low = new Array(n).fill(-1);
    const onStack = new Array(n).fill(false);
    const stack = [];
    let timer = 0;
    let count = 0;

    function visit(v) {
        stack.push(v);
        onStack[v] = true;
        let reach = timer++; // the smallest number this part has an edge back to
        index[v] = low[v] = reach;
        for (const to of adj[v]) {
            if (index[to] === -1) {
                visit(to);
                low[v] = reach = Math.min(reach, low[to]);
            } else if (onStack[to]) {
                low[v] = reach = Math.min(reach, index[to]);
            }
        }
        if (reach === index[v]) {
            let w;
            do {
                w = stack.pop();
                onStack[w] = false;
            } while (w !== v);
            count++;
        }
    }

    for (let v = 0; v < n; v++) {
        if (index[v] === -1) visit(v);
    }
    return count;
}
