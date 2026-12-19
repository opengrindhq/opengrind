function cloneGraph(node) {
    if (!node) return null;
    const originals = [];
    const copies = [];
    const stack = [node];
    while (stack.length > 0) {
        const current = stack.pop();
        if (originals.some((seen) => seen === current)) continue;
        originals.push(current);
        copies.push(new Node(current.val));
        stack.push(...current.neighbors);
    }

    const indexOf = (target) => {
        for (let i = 0; i < originals.length; i++) {
            if (originals[i] === target) return i;
        }
        return -1;
    };

    for (let i = 0; i < originals.length; i++) {
        copies[i].neighbors = originals[i].neighbors.map((x) => copies[indexOf(x)]);
    }
    return copies[0];
}
