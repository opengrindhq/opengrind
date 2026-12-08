def construct_from_pre_post(preorder: list[int], postorder: list[int]):
    # Wrong on purpose: hangs everything below the root on the left, so no right child is ever built.
    def build(pre: list[int], post: list[int]):
        if not pre:
            return None
        root = TreeNode(pre[0])
        root.left = build(pre[1:], post[:-1])
        return root

    return build(preorder, postorder)
