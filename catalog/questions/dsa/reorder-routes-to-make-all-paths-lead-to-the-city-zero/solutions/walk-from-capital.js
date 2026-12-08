function minReorder(n, connections) {
    const neighbours = Array.from({length: n}, () => []);
    for (const [a, b] of connections) {
        neighbours[a].push([b, 1]);
        neighbours[b].push([a, 0]);
    }
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const pending = [0];
    let changes = 0;
    for (let i = 0; i < pending.length; i++) {
        for (const [next, cost] of neighbours[pending[i]]) {
            if (!seen[next]) {
                seen[next] = true;
                changes += cost;
                pending.push(next);
            }
        }
    }
    return changes;
}
