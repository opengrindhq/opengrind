def bst_from_preorder(preorder):
    def build(lo, hi):
        if lo >= hi:
            return None
        root = preorder[lo]
        # Bug: the search stops one value short of the end of the block.
        a, b = lo + 1, hi - 1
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
