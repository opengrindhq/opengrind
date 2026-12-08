def construct_from_pre_post(preorder: list[int], postorder: list[int]):
    # Wrong on purpose: sizes the left side without counting the left root's own position.
    position = {value: i for i, value in enumerate(postorder)}

    def build(pre_start: int, post_start: int, size: int):
        if size == 0:
            return None
        root = TreeNode(preorder[pre_start])
        if size == 1:
            return root
        left_size = position[preorder[pre_start + 1]] - post_start
        root.left = build(pre_start + 1, post_start, left_size)
        root.right = build(pre_start + 1 + left_size, post_start + left_size, size - 1 - left_size)
        return root

    return build(0, 0, len(preorder))
