def lowest_common_ancestor(root, p, q):
    # Wrong on purpose: a node is never counted as its own ancestor, so one value above the other gives its parent.
    parent = {}
    present = {root.val}
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                parent[child.val] = node.val
                present.add(child.val)
                stack.append(child)
    if p not in present or q not in present:
        return []

    ancestors = set()
    x = p
    while x in parent:
        x = parent[x]
        ancestors.add(x)
    x = q
    while x not in ancestors:
        x = parent[x]
    return [x]
