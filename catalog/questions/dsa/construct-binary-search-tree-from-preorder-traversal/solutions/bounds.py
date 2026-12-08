def bst_from_preorder(preorder):
    pos = 0

    def build(low, high):
        nonlocal pos
        # The next value joins this subtree only if it lies strictly between the limits.
        if pos == len(preorder) or not low < preorder[pos] < high:
            return None
        value = preorder[pos]
        pos += 1
        node = TreeNode(value)
        node.left = build(low, value)
        node.right = build(value, high)
        return node

    return build(float("-inf"), float("inf"))
