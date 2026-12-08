function reachableCounts(n, sources, targets) {
    const adj = Array.from({length: n}, () => []);
    for (let k = 0; k < sources.length; k++) {
        adj[sources[k]].push(targets[k]);
    }
    const result = [];
    for (let start = 0; start < n; start++) {
        const seen = new Array(n).fill(false);
        seen[start] = true;
        const queue = [start];
        let head = 0, count = 0;
        while (head < queue.length) {
            const node = queue[head++];
            count++;
            for (const nxt of adj[node]) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    queue.push(nxt);
                }
            }
        }
        result.push(count);
    }
    return result;
}
