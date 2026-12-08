def balance_bst(root):
    # Wrong on purpose: splits by the value range, not by how many values sit on each side.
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
    return _build(values)


def _build(values):
    if not values:
        return None
    mid = (values[0] + values[-1]) / 2
    pivot = min(range(len(values)), key=lambda i: abs(values[i] - mid))
    return TreeNode(values[pivot], _build(values[:pivot]), _build(values[pivot + 1:]))
