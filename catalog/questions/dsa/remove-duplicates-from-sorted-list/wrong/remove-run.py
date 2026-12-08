def delete_duplicates(head):
    # Wrong on purpose: removes every node that has an equal neighbour, so a repeated value vanishes.
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    keep = []
    for i, v in enumerate(values):
        left = i > 0 and values[i - 1] == v
        right = i + 1 < len(values) and values[i + 1] == v
        if not left and not right:
            keep.append(v)
    dummy = ListNode(0)
    tail = dummy
    for v in keep:
        tail.next = ListNode(v)
        tail = tail.next
    return dummy.next
