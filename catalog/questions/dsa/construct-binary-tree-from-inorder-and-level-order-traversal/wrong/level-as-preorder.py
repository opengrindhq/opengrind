def construct_tree(inorder: list[int], level_order: list[int]) -> TreeNode | None:
    # Wrong on purpose: each call takes the next unused level-order value as its root,
    # as if the level order were a preorder, without checking it lies in this piece.
    pos = {value: i for i, value in enumerate(inorder)}
    nxt = [0]

    def build(lo: int, hi: int) -> TreeNode | None:
        if lo >= hi or nxt[0] >= len(level_order):
            return None
        value = level_order[nxt[0]]
        nxt[0] += 1
        root = TreeNode(value)
        mid = pos[value]
        root.left = build(lo, mid)
        root.right = build(mid + 1, hi)
        return root

    return build(0, len(inorder))
