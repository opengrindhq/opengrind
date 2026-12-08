def recover_tree(root: TreeNode) -> None:
    first = None
    second = None
    previous = None

    def visit(node):
        nonlocal first, second, previous
        if previous is not None and previous.val > node.val:
            if first is None:
                first = previous
            second = node
        previous = node

    node = root
    while node is not None:
        if node.left is None:
            visit(node)
            node = node.right
        else:
            predecessor = node.left
            while predecessor.right is not None and predecessor.right is not node:
                predecessor = predecessor.right
            if predecessor.right is None:
                predecessor.right = node
                node = node.left
            else:
                predecessor.right = None
                visit(node)
                node = node.right

    if first is not None and second is not None:
        first.val, second.val = second.val, first.val
