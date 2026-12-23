def bst_from_preorder(preorder):
    def build(lo, hi):
        # preorder[lo:hi] is exactly one subtree.
        if lo >= hi:
            return None
        root = preorder[lo]
        # Values below the root come first, then values above it: binary search for the first one above.
        a, b = lo + 1, hi
        while a < b:
            mid = (a + b) // 2
            if preorder[mid] > root:
                b = mid
            else:
                a = mid + 1
        # The right block starts here. When no value is above the root, this is the end of the piece.
        split = a
        node = TreeNode(root)
        node.left = build(lo + 1, split)
        node.right = build(split, hi)
        return node

    return build(0, len(preorder))
