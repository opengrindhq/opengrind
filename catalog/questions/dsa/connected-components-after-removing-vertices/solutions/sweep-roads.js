function componentsAfterRemoval(n, edges, invaders) {
    const gone = new Array(n).fill(false);
    for (const v of invaders) gone[v] = true;
    const grouped = new Array(n).fill(false);
    const result = [];
    for (let start = 0; start < n; start++) {
        if (gone[start] || grouped[start]) continue;
        grouped[start] = true;
        const group = [start];
        let grew = true;
        while (grew) {
            grew = false;
            for (const [u, v] of edges) {
                if (gone[u] || gone[v] || grouped[u] === grouped[v]) continue;
                // One end is in the group and the other isn't: pull that one in.
                const joined = grouped[u] ? v : u;
                grouped[joined] = true;
                group.push(joined);
                grew = true;
            }
        }
        group.sort((a, b) => a - b);
        result.push(group);
    }
    return result;
}
