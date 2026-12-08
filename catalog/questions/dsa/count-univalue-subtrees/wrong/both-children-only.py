def count_univalue_subtrees(root):
    count = 0

    def is_univalue(node):
        nonlocal count
        if node is None:
            return True
        left_ok = is_univalue(node.left)
        right_ok = is_univalue(node.right)
        if node.left is None and node.right is None:
            count += 1
            return True
        # Wrong: a node with only one child is never counted.
        if node.left is None or node.right is None:
            return False
        if left_ok and right_ok and node.left.val == node.val and node.right.val == node.val:
            count += 1
            return True
        return False

    is_univalue(root)
    return count
