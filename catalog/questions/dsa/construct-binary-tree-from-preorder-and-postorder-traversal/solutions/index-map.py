def construct_from_pre_post(preorder: list[int], postorder: list[int]):
    position = {value: i for i, value in enumerate(postorder)}

    def build(pre_start: int, post_start: int, size: int):
        # preorder[pre_start:...] and postorder[post_start:...] describe the same subtree of this size.
        if size == 0:
            return None
        root = TreeNode(preorder[pre_start])
        if size == 1:
            return root
        left_size = position[preorder[pre_start + 1]] - post_start + 1
        root.left = build(pre_start + 1, post_start, left_size)
        root.right = build(pre_start + 1 + left_size, post_start + left_size, size - 1 - left_size)
        return root

    return build(0, 0, len(preorder))
