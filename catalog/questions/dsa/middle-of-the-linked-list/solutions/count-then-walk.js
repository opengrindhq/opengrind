function middleNode(head) {
    let count = 0;
    let node = head;
    while (node !== null) {
        count++;
        node = node.next;
    }
    const steps = Math.floor(count / 2); // from the head, this many links lead to the middle
    node = head;
    for (let step = 1; step <= steps; step++) {
        node = node.next;
    }
    return node;
}
