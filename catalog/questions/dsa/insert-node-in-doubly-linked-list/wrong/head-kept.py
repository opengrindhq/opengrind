def insert_node(head: Node, k: int, val: int) -> Node:
    # Wrong on purpose: at position 0 the old head is returned instead of the new node.
    node = Node(val, None, None)
    if k == 0:
        node.next = head
        if head is not None:
            head.prev = node
        return head
    before = head
    for _ in range(k - 1):
        before = before.next
    after = before.next
    node.prev = before
    node.next = after
    before.next = node
    if after is not None:
        after.prev = node
    return head
