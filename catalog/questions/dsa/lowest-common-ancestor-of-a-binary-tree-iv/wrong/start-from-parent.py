def lowest_common_ancestor(root, nodes):
    # Every climb starts at the parent, so a listed node never counts as its own ancestor.
    parent = {root.val: None}
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child:
                parent[child.val] = node.val
                stack.append(child)
    common = None
    for v in nodes:
        chain = set()
        cur = parent[v]
        while cur is not None:
            chain.add(cur)
            cur = parent[cur]
        common = chain if common is None else common & chain
    cur = parent[nodes[0]]
    while cur is not None and cur not in common:
        cur = parent[cur]
    return cur
