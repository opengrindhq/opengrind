def count_univalue_subtrees(root):
    count = 0

    # True when the subtree under node holds one value; counts each such subtree.
    def is_univalue(node):
        nonlocal count
        if node is None:
            return True
        # Ask both sides before deciding, so every subtree below gets counted.
        left_ok = is_univalue(node.left)
        right_ok = is_univalue(node.right)
        left_same = node.left is None or node.left.val == node.val
        right_same = node.right is None or node.right.val == node.val
        univalue = left_ok and right_ok and left_same and right_same
        if univalue:
            count += 1
        return univalue

    is_univalue(root)
    return count
