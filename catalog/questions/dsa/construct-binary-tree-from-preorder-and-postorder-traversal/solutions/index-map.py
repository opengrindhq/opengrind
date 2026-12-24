def construct_from_pre_post(preorder: list[int], postorder: list[int]):
    position = {value: i for i, value in enumerate(postorder)}

    def build(pre_start: int, post_start: int, size: int):
        # preorder[pre_start:pre_start + size] and postorder[post_start:post_start + size] hold the same subtree.
        if size == 0:
            return None
        value = preorder[pre_start]
        if size == 1:
            leaf = TreeNode(value)
            return leaf
        left_root = preorder[pre_start + 1]
        left_end = position[left_root]
        left_size = left_end - post_start + 1
        right_size = size - 1 - left_size
        root = TreeNode(value)
        root.left = build(pre_start + 1, post_start, left_size)
        root.right = build(pre_start + 1 + left_size, post_start + left_size, right_size)
        return root

    return build(0, 0, len(preorder))
