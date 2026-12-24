function minReorder(n, connections) {
    const adjacent = Array.from({length: n}, () => []);
    connections.forEach(([a, b], index) => {
        adjacent[a].push([b, index]);
        adjacent[b].push([a, index]);
    });
    let changes = 0;
    for (let index = 0; index < connections.length; index++) {
        // Cut this road, then see whether city 0 is still joined to the road's start city.
        const a = connections[index][0];
        const reached = new Set([0]);
        const stack = [0];
        while (stack.length > 0) {
            const city = stack.pop();
            for (const [nxt, road] of adjacent[city]) {
                if (road !== index && !reached.has(nxt)) {
                    reached.add(nxt);
                    stack.push(nxt);
                }
            }
        }
        if (reached.has(a)) {
            changes++;
        }
    }
    return changes;
}
