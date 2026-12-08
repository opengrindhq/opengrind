function insertNode(head, k, val) {
    const node = new Node(val, null, null);
    if (k === 0) {
        node.next = head;
        if (head !== null) head.prev = node;
        return node;
    }
    let before = head;
    for (let i = 0; i < k - 1; i++) before = before.next;
    const after = before.next;
    node.prev = before;
    node.next = after;
    before.next = node;
    if (after !== null) after.prev = node;
    return head;
}
