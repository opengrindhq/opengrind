function maxCycleWeight(target, weight) {
    const n = target.length;
    const owner = new Array(n).fill(-1);
    const position = new Array(n).fill(0);
    const path = [];
    let best = -Infinity;
    for (let start = 0; start < n; start++) {
        if (owner[start] !== -1) continue;
        path.length = 0;
        let node = start;
        while (owner[node] === -1) {
            owner[node] = start;
            position[node] = path.length;
            path.push(node);
            node = target[node];
        }
        if (owner[node] === start) {
            const first = position[node];
            let total = 0;
            for (let i = first; i < path.length; i++) total += weight[path[i]];
            best = Math.max(best, total);
        }
    }
    return best;
}
