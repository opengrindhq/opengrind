def balance_bst(root):
    # Read the values in order with an explicit stack, so a 10,000-node chain never overflows the call stack.
    values = []
    stack = []
    node = root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        values.append(node.val)
        node = node.right
    return _build(values, 0, len(values))


def _build(values, lo, hi):
    if lo >= hi:
        return None
    mid = (lo + hi) // 2
    return TreeNode(values[mid], _build(values, lo, mid), _build(values, mid + 1, hi))
