def copy_random_list(head):
    nodes, copies = [], []
    node = head
    while node is not None:
        nodes.append(node)
        copies.append(Node(node.val))
        node = node.next
    for i, node in enumerate(nodes):
        copy = copies[i]
        if i + 1 < len(nodes):
            copy.next = copies[i + 1]
        if node.random is not None:
            j = 0
            while nodes[j] is not node.random:  # compare nodes, not values
                j += 1
            copy.random = copies[j]
    return copies[0] if copies else None
