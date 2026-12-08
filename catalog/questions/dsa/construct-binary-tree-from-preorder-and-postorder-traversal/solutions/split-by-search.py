def construct_from_pre_post(preorder: list[int], postorder: list[int]):
    if not preorder:
        return None
    root = TreeNode(preorder[0])
    if len(preorder) == 1:
        return root
    # The left side starts right after the root in preorder and ends at the left root's place in postorder.
    left_size = postorder.index(preorder[1]) + 1
    root.left = construct_from_pre_post(preorder[1:1 + left_size], postorder[:left_size])
    root.right = construct_from_pre_post(preorder[1 + left_size:], postorder[left_size:-1])
    return root
