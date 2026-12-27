function removeCycle(values, pos) {
    const n = values.length;
    const nodes = values.map((v) => ({ val: v, next: null }));
    for (let i = 0; i + 1 < n; i++) nodes[i].next = nodes[i + 1];
    if (pos >= 0) nodes[n - 1].next = nodes[pos];
    const head = nodes[0];
    const seen = new Set();
    let tail = null; // the node passed just before this one
    let node = head;
    while (node !== null) {
        if (seen.has(node)) {
            tail.next = null; // tail's link led back to a node already passed
            break;
        }
        seen.add(node);
        tail = node;
        node = node.next;
    }
    const result = [];
    let read = head;
    for (let i = 0; i < n; i++) {
        result.push(read.val);
        read = read.next;
    }
    return result;
}
