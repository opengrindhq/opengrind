def construct_from_pre_post(preorder: list[int], postorder: list[int]):
    if not preorder:
        return None
    value = preorder[0]
    if len(preorder) == 1:
        leaf = TreeNode(value)
        return leaf
    # The left side starts right after the root in preorder and ends at the left root's place in postorder.
    left_root = preorder[1]
    left_size = postorder.index(left_root) + 1
    left_pre, left_post = preorder[1:1 + left_size], postorder[:left_size]
    right_pre, right_post = preorder[1 + left_size:], postorder[left_size:-1]
    root = TreeNode(value)
    root.left = construct_from_pre_post(left_pre, left_post)
    root.right = construct_from_pre_post(right_pre, right_post)
    return root
