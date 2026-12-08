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
        node = TreeNode(root)
        node.left = build(lo + 1, a)
        node.right = build(a, hi)
        return node

    return build(0, len(preorder))
