def lowest_common_ancestor(root, p, q):
    parent = {}
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                stack.append(child)
    marked = set()
    ancestor = p
    while ancestor is not None:
        marked.add(ancestor)
        ancestor = parent.get(ancestor)
    candidate = q
    while candidate not in marked:
        candidate = parent[candidate]
    return candidate
