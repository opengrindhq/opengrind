def construct_tree(inorder: list[int], level_order: list[int]) -> TreeNode | None:
    # rank[value] is the value's place in the level order: a smaller place is never lower in the tree.
    rank = {value: place for place, value in enumerate(level_order)}

    def build(lo: int, hi: int) -> TreeNode | None:
        # inorder[lo:hi] holds one whole subtree.
        size = hi - lo
        if size == 0:
            return None
        top = lo
        best = rank[inorder[lo]]
        for i in range(lo + 1, hi):
            place = rank[inorder[i]]
            if place < best:
                top = i
                best = place
        root_value = inorder[top]
        root = TreeNode(root_value)
        root.left = build(lo, top)
        root.right = build(top + 1, hi)
        return root

    return build(0, len(inorder))
