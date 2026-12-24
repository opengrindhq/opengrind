function deleteNode(node) {
    let current = node;
    while (current.next.next !== null) {
        current.val = current.next.val;
        current = current.next;
    }
    current.val = current.next.val;
    current.next = null;
}
