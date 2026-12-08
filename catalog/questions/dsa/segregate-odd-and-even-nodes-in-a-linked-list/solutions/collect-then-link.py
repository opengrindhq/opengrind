def segregate_odd_even_nodes(head):
    odd_nodes, even_nodes = [], []
    node = head
    while node is not None:
        if node.val % 2 == 1:
            odd_nodes.append(node)
        else:
            even_nodes.append(node)
        node = node.next

    nodes = odd_nodes + even_nodes
    if not nodes:
        return None
    for i in range(len(nodes) - 1):
        nodes[i].next = nodes[i + 1]
    nodes[-1].next = None
    return nodes[0]
