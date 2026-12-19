function cloneGraph(node) {
    if (!node) return null;
    const copies = new Map();
    const cloneFrom = (current) => {
        if (copies.has(current)) return copies.get(current);
        const clone = new Node(current.val);
        copies.set(current, clone);
        for (const x of current.neighbors) {
            clone.neighbors.push(cloneFrom(x));
        }
        return clone;
    };
    return cloneFrom(node);
}
