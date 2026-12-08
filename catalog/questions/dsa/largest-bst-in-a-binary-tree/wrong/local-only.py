def largest_bst_size(root):
    # Wrong on purpose: a node only compares itself with its two children, not with the whole side.
    best = 0

    def walk(node):
        nonlocal best
        if node is None:
            return True, 0
        ok_l, size_l = walk(node.left)
        ok_r, size_r = walk(node.right)
        local = (node.left is None or node.left.val < node.val) and (node.right is None or node.right.val > node.val)
        if ok_l and ok_r and local:
            size = size_l + size_r + 1
            best = max(best, size)
            return True, size
        return False, 0

    walk(root)
    return best
