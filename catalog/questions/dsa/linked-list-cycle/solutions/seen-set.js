function hasCycle(head) {
    const seen = new Set();
    let node = head;
    while (node !== null) {
        if (seen.has(node)) return true;
        seen.add(node);
        node = node.next;
    }
    return false;
}
