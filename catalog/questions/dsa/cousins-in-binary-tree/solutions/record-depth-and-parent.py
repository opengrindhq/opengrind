def is_cousins(root: TreeNode, x: int, y: int) -> bool:
    found = {}

    def walk(node, parent, depth):
        if node is None:
            return
        if node.val == x or node.val == y:
            found[node.val] = (depth, parent)
        walk(node.left, node.val, depth + 1)
        walk(node.right, node.val, depth + 1)

    walk(root, None, 0)
    depth_x, parent_x = found[x]
    depth_y, parent_y = found[y]
    return depth_x == depth_y and parent_x != parent_y
