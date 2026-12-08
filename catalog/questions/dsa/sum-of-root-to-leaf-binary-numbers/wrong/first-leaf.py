def sum_root_to_leaf(root):
    # Wrong on purpose: returns the number of the first leaf it reaches and ignores the rest.
    def walk(node, so_far):
        if node is None:
            return None
        so_far = so_far * 2 + node.val
        if node.left is None and node.right is None:
            return so_far
        found = walk(node.left, so_far)
        if found is not None:
            return found
        return walk(node.right, so_far)

    result = walk(root, 0)
    return 0 if result is None else result
