def build_tree(inorder: list[int], postorder: list[int]):
    def build(in_lo: int, in_hi: int, post_lo: int, post_hi: int):
        # inorder[in_lo:in_hi] and postorder[post_lo:post_hi] describe the same subtree.
        if in_lo >= in_hi:
            return None
        root_value = postorder[post_hi - 1]
        mid = inorder.index(root_value, in_lo, in_hi)
        left_size = mid - in_lo
        node = TreeNode(root_value)
        node.left = build(in_lo, mid, post_lo, post_lo + left_size)
        node.right = build(mid + 1, in_hi, post_lo + left_size, post_hi - 1)
        return node

    return build(0, len(inorder), 0, len(postorder))
