def build_tree(inorder: list[int], postorder: list[int]):
    # Wrong on purpose: builds the left side before the right side, but postorder is read from the end.
    position = {value: i for i, value in enumerate(inorder)}
    next_index = [len(postorder) - 1]

    def build(lo: int, hi: int):
        if lo > hi:
            return None
        value = postorder[next_index[0]]
        next_index[0] -= 1
        mid = position[value]
        node = TreeNode(value)
        node.left = build(lo, mid - 1)
        node.right = build(mid + 1, hi)
        return node

    return build(0, len(inorder) - 1)
