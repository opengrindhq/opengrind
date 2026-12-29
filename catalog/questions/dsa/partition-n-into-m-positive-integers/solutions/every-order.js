function partitionIntoParts(n, m) {
    const found = new Map();
    const order = [];
    function build(remaining, partsLeft) {
        if (partsLeft === 1) {
            // The last part takes all that is left. Every order of the same parts sorts the same way.
            const combo = [...order, remaining].sort((a, b) => a - b);
            found.set(combo.join(","), combo);
            return;
        }
        // Leave at least 1 for each later part.
        for (let part = 1; part <= remaining - partsLeft + 1; part++) {
            order.push(part);
            build(remaining - part, partsLeft - 1);
            order.pop();
        }
    }
    build(n, m);
    return Array.from(found.values());
}
