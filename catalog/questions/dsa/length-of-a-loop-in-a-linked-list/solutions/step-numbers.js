function loopLength(head) {
    const firstStep = new Map();
    let node = head;
    let step = 0;
    while (node !== null) {
        if (firstStep.has(node)) {
            const first = firstStep.get(node);
            const length = step - first;
            return length;
        }
        firstStep.set(node, step);
        node = node.next;
        step++;
    }
    return 0;
}
