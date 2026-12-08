def copy_random_list(head):
    nodes = []
    node = head
    while node is not None:
        nodes.append(node)
        node = node.next
    copies = [Node(n.val) for n in nodes]
    for i, n in enumerate(nodes):
        if i + 1 < len(nodes):
            copies[i].next = copies[i + 1]
        if n.random is not None:
            j = 0
            while nodes[j] is not n.random:
                j += 1
            copies[i].random = copies[j]
    return copies[0] if copies else None
