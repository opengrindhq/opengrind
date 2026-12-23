def vertical_traversal(root: TreeNode) -> list[list[int]]:
    if root is None:
        return []
    nodes = []
    stack = [(root, 0, 0)]
    while stack:
        node, col, row = stack.pop()
        nodes.append((col, row, node.val))
        if node.left:
            stack.append((node.left, col - 1, row + 1))
        if node.right:
            stack.append((node.right, col + 1, row + 1))
    leftmost = min(c for c, _, _ in nodes)
    rightmost = max(c for c, _, _ in nodes)
    result = []
    for column in range(leftmost, rightmost + 1):
        found = sorted((row, val) for c, row, val in nodes if c == column)
        result.append([val for _, val in found])
    return result
