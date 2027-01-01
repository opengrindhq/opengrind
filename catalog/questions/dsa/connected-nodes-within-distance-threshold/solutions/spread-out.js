function connectedQueries(positions, threshold, queries) {
    const n = positions.length;
    const group = new Array(n).fill(-1);
    let groups = 0;
    for (let start = 0; start < n; start++) {
        if (group[start] !== -1) continue;
        group[start] = groups;
        const waiting = [start];
        while (waiting.length > 0) {
            const node = waiting.pop();
            const here = positions[node];
            const found = [];
            for (let other = 0; other < n; other++) {
                const distance = Math.abs(positions[other] - here);
                if (distance <= threshold && group[other] === -1) {
                    group[other] = groups;
                    found.push(other);
                }
            }
            for (const other of found) waiting.push(other);
        }
        groups++;
    }
    return queries.map(([a, b]) => group[a] === group[b]);
}
