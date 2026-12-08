function connectedQueries(positions, threshold, queries) {
    const n = positions.length;
    const order = positions.map((_, i) => i).sort((a, b) => positions[a] - positions[b]);
    const group = new Array(n).fill(0);
    for (let k = 1; k < n; k++) {
        const gap = positions[order[k]] - positions[order[k - 1]];
        group[order[k]] = group[order[k - 1]] + (gap > threshold ? 1 : 0);
    }
    return queries.map(([a, b]) => group[a] === group[b]);
}
