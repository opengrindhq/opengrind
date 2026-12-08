def swap_nodes(head, k):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    last = len(values) - k
    values[k - 1], values[last] = values[last], values[k - 1]
    node = head
    for value in values:
        node.val = value
        node = node.next
    return head
