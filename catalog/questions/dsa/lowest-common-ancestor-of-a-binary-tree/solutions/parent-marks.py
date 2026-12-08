def lowest_common_ancestor(root, p, q):
    parent = {}
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                parent[id(child)] = node
                stack.append(child)
    marked = set()
    node = p
    while node is not None:
        marked.add(id(node))
        node = parent.get(id(node))
    node = q
    while id(node) not in marked:
        node = parent[id(node)]
    return node
