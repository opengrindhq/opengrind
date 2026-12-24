def swap_nodes(head, k):
    node = head
    values = []
    while node is not None:
        values.append(node.val)
        node = node.next
    front = k - 1
    back = len(values) - k
    values[front], values[back] = values[back], values[front]
    node = head
    for value in values:
        node.val = value
        node = node.next
    return head
