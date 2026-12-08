def delete_at(head, position):
    node = head
    for _ in range(position):
        node = node.next
    if node.prev is None:
        head = node.next
    else:
        node.prev.next = node.next
    if node.next is not None:
        node.next.prev = node.prev
    return head
