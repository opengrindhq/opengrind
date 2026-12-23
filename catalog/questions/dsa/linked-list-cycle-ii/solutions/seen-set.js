function detectCycle(head) {
    const seen = new Set();
    let node = head;
    while (node !== null) {
        if (seen.has(node)) return node;
        seen.add(node);
        node = node.next;
    }
    return null;
}
