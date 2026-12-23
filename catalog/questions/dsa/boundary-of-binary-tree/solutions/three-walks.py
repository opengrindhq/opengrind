def boundary_of_binary_tree(root):
    if root is None:
        return []
    result = [root.val]

    # The left side, top down, up to its first leaf.
    left_node = root.left
    while left_node is not None and (left_node.left is not None or left_node.right is not None):
        result.append(left_node.val)
        left_node = left_node.left if left_node.left is not None else left_node.right

    # The leaves, left to right. Starting below the root keeps a lone root from counting as a leaf.
    def collect_leaves(node):
        if node is None:
            return
        leaf = node.left is None and node.right is None
        if leaf:
            result.append(node.val)
            return
        collect_leaves(node.left)
        collect_leaves(node.right)

    collect_leaves(root.left)
    collect_leaves(root.right)

    # The right side is met top down, so it is held in a list of its own and added in reverse.
    right = []
    right_node = root.right
    while right_node is not None and (right_node.left is not None or right_node.right is not None):
        right.append(right_node.val)
        right_node = right_node.right if right_node.right is not None else right_node.left
    result.extend(reversed(right))
    return result
