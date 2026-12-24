def count_univalue_subtrees(root):
    count = 0

    def visit(node):
        nonlocal count
        if node is None:
            return
        visit(node.left)
        visit(node.right)
        # Wrong: only the direct children are compared with the node.
        matches = all(child is None or child.val == node.val for child in (node.left, node.right))
        if matches:
            count += 1

    visit(root)
    return count
