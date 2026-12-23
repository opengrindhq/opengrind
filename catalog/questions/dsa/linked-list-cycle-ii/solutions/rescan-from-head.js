function detectCycle(head) {
    let node = head, steps = 0;
    while (node) {
        let probe = head;
        for (let i = 0; i < steps; i++) {
            if (probe === node) return node;
            probe = probe.next;
        }
        node = node.next;
        steps++;
    }
    return null;
}
