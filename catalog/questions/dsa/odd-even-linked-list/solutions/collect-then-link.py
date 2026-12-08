def odd_even_list(head):
    nodes = []
    node = head
    while node:
        nodes.append(node)
        node = node.next
    order = nodes[0::2] + nodes[1::2]
    for a, b in zip(order, order[1:]):
        a.next = b
    if order:
        order[-1].next = None
    return order[0] if order else None
