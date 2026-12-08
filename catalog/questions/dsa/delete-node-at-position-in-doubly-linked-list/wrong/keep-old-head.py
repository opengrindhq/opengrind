def delete_at(head, position):
    # Wrong on purpose: when the first node is removed, the original head is still returned.
    node = head
    for _ in range(position):
        node = node.next
    if node.prev is not None:
        node.prev.next = node.next
    if node.next is not None:
        node.next.prev = node.prev
    return head
