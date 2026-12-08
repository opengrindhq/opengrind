def construct_tree(inorder: list[int], level_order: list[int]) -> TreeNode | None:
    rank = {value: i for i, value in enumerate(level_order)}

    def build(lo: int, hi: int) -> TreeNode | None:
        if lo >= hi:
            return None
        top = lo
        for i in range(lo + 1, hi):
            if rank[inorder[i]] < rank[inorder[top]]:
                top = i
        root = TreeNode(inorder[top])
        root.left = build(lo, top)
        root.right = build(top + 1, hi)
        return root

    return build(0, len(inorder))
