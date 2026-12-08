function deleteAt(head, position) {
    let node = head;
    for (let i = 0; i < position; i++) node = node.next;
    if (!node.prev) head = node.next;
    else node.prev.next = node.next;
    if (node.next) node.next.prev = node.prev;
    return head;
}
