def max_path_sum(root: TreeNode) -> int:
    # Collect the nodes so that every node appears before its parent in the reversed list.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    # gain[node]: the best path that starts at node and goes down one side, or stops at node.
    gain = {}
    best = root.val
    for node in reversed(order):
        left = max(gain[node.left], 0) if node.left is not None else 0
        right = max(gain[node.right], 0) if node.right is not None else 0
        # bend: the best path whose highest node is this one, down both sides.
        bend = node.val + left + right
        best = max(best, bend)
        # up: what this node hands its parent, one side only.
        up = node.val + max(left, right)
        gain[node] = up
    return best
