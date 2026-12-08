def greatest_to_right(head):
    # Wrong on purpose: each node looks only at the node right after it.
    values = []
    node = head
    while node:
        values.append(node.val)
        node = node.next
    n = len(values)
    return [values[i + 1] if i + 1 < n else -1 for i in range(n)]
