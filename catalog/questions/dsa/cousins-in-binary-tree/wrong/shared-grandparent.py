def is_cousins(root: TreeNode, x: int, y: int) -> bool:
    # Wrong on purpose: also demands that the two parents have the same parent.
    found = {}

    def walk(node, parent, grandparent, depth):
        if node is None:
            return
        if node.val == x or node.val == y:
            found[node.val] = (depth, parent, grandparent)
        walk(node.left, node.val, parent, depth + 1)
        walk(node.right, node.val, parent, depth + 1)

    walk(root, None, None, 0)
    depth_x, parent_x, grand_x = found[x]
    depth_y, parent_y, grand_y = found[y]
    return depth_x == depth_y and parent_x != parent_y and grand_x == grand_y
