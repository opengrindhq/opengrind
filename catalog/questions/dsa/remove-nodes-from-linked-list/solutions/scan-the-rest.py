def remove_nodes(head):
    # Copy the values into an array, so any of them can be looked at.
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    # For each value, find the largest value after it. 0 means there is none.
    kept = []
    for i, value in enumerate(values):
        largest_after = 0
        for later in range(i + 1, len(values)):
            largest_after = max(largest_after, values[later])
        if value >= largest_after:
            kept.append(value)
    # Build a new list from the kept values.
    dummy = ListNode(0)
    tail = dummy
    for value in kept:
        tail.next = ListNode(value)
        tail = tail.next
    return dummy.next
