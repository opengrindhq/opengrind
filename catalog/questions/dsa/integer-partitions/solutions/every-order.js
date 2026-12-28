function partitions(n) {
    const found = new Map();
    const order = [];
    function walk(remaining) {
        if (remaining === 0) {
            // Every order of the same parts sorts the same way, so the map keeps it once.
            const combo = order.slice().sort((a, b) => a - b);
            found.set(combo.join(","), combo);
            return;
        }
        for (let part = 1; part <= remaining; part++) {
            order.push(part);
            walk(remaining - part);
            order.pop();
        }
    }
    walk(n);
    return Array.from(found.values());
}
