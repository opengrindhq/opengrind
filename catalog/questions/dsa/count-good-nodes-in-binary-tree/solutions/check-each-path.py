def good_nodes(root: TreeNode) -> int:
    if root is None:
        return 0
    # Record each node's parent by walking the tree once.
    parent = {}
    nodes = []
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                stack.append(child)
    count = 0
    for node in nodes:
        good = True
        current = node
        while current is not None:
            value = current.val
            if value > node.val:
                good = False
                break
            current = parent.get(current)
        if good:
            count += 1
    return count
