def flatten(root: TreeNode) -> None:
    nodes = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        nodes.append(node)
        if node.right is not None:
            stack.append(node.right)
        if node.left is not None:
            stack.append(node.left)
    for current, following in zip(nodes, nodes[1:]):
        current.left = None
        current.right = following
    if nodes:
        nodes[-1].left = None
        nodes[-1].right = None
