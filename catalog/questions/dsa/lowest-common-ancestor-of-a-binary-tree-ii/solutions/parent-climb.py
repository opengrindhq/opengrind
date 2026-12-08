def lowest_common_ancestor(root, p, q):
    # One pass records each node's parent. Values are distinct, so a value identifies its node.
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

    # Collect p and each of its ancestors, then climb from q until we reach that set.
    ancestors = {p}
    x = p
    while x in parent:
        x = parent[x]
        ancestors.add(x)
    x = q
    while x not in ancestors:
        x = parent[x]
    return [x]
