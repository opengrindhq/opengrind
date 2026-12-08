def odd_even_list(head):
    count = 0
    node = head
    while node:
        count += 1
        node = node.next
    order = list(range(0, count, 2)) + list(range(1, count, 2))
    nodes = []
    for index in order:
        node = head
        for _ in range(index):
            node = node.next
        nodes.append(node)
    for a, b in zip(nodes, nodes[1:]):
        a.next = b
    if nodes:
        nodes[-1].next = None
    return nodes[0] if nodes else None
