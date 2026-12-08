function cloneGraph(node) {
    if (node === null) return null;
    const copies = new Map();
    const copy = (n) => {
        if (copies.has(n)) return copies.get(n);
        const c = new Node(n.val);
        copies.set(n, c);
        c.neighbors = n.neighbors.map(copy);
        return c;
    };
    return copy(node);
}
