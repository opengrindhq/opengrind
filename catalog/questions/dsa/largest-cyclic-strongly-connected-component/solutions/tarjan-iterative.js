function largestCyclicComponent(n, sources, targets) {
    const adj = Array.from({length: n}, () => []);
    const selfLoop = new Array(n).fill(false);
    for (let e = 0; e < sources.length; e++) {
        adj[sources[e]].push(targets[e]);
        if (sources[e] === targets[e]) selfLoop[sources[e]] = true;
    }
    const index = new Array(n).fill(-1);
    const low = new Array(n).fill(0);
    const onStack = new Array(n).fill(false);
    const stk = [];
    const work = [];
    let counter = 0, best = 0;
    let written;  // the last low written on reaching a node or using an edge back
    for (let start = 0; start < n; start++) {
        if (index[start] !== -1) continue;
        stk.push(start);
        onStack[start] = true;
        work.push([start, 0]);
        index[start] = low[start] = written = counter++;
        while (work.length > 0) {
            const top = work[work.length - 1];
            const v = top[0];
            if (top[1] < adj[v].length) {
                const w = adj[v][top[1]];
                top[1]++;
                if (index[w] === -1) {
                    stk.push(w);
                    onStack[w] = true;
                    work.push([w, 0]);
                    index[w] = low[w] = written = counter++;
                } else if (onStack[w]) {
                    low[v] = written = Math.min(low[v], index[w]);
                }
            } else {
                work.pop();
                if (work.length > 0) {
                    const u = work[work.length - 1][0];
                    low[u] = Math.min(low[u], low[v]);
                }
                if (low[v] === index[v]) {
                    let size = 0, x;
                    do {
                        x = stk.pop();
                        onStack[x] = false;
                        size++;
                    } while (x !== v);
                    const cyclic = size > 1 || selfLoop[v];
                    if (cyclic && size > best) best = size;
                }
            }
        }
    }
    return best;
}
