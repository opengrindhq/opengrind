function connectedQueries(positions, threshold, queries) {
    const n = positions.length;
    const order = positions.map((_, i) => i).sort((a, b) => positions[a] - positions[b]);
    const group = new Array(n).fill(-1);
    let current = 0;
    group[order[0]] = current;
    for (let k = 1; k < n; k++) {
        const node = order[k];
        const left = positions[order[k - 1]];
        const right = positions[node];
        const gap = right - left;
        if (gap > threshold) current++;
        group[node] = current;
    }
    const answer = [];
    for (const [a, b] of queries) answer.push(group[a] === group[b]);
    return answer;
}
