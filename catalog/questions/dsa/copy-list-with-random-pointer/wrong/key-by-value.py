def copy_random_list(head):
    made, order = {}, []
    node = head
    while node is not None:
        copy = Node(node.val)
        made[node.val] = copy
        order.append((node, copy))
        node = node.next
    for i, (original, copy) in enumerate(order):
        copy.next = order[i + 1][1] if i + 1 < len(order) else None
        copy.random = made[original.random.val] if original.random is not None else None
    return order[0][1] if order else None
