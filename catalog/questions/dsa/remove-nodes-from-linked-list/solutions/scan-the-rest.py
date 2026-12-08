def remove_nodes(head):
    values = []
    cur = head
    while cur is not None:
        values.append(cur.val)
        cur = cur.next
    # Look at each value and scan everything after it for a strictly bigger one.
    kept = []
    for i, value in enumerate(values):
        if all(later <= value for later in values[i + 1:]):
            kept.append(value)
    dummy = ListNode(0)
    tail = dummy
    for value in kept:
        tail.next = ListNode(value)
        tail = tail.next
    return dummy.next
