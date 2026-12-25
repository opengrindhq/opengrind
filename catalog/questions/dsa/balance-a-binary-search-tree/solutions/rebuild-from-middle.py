def balance_bst(root):
    # Read the values in order with an explicit stack, so a 10,000-node chain never overflows the call stack.
    values = []
    pending = []
    node = root
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        top = pending.pop()
        values.append(top.val)
        node = top.right

    def build_range(lo, hi):
        # Builds the tree for the positions from lo up to, but not including, hi.
        if lo >= hi:
            return None
        mid = (lo + hi) // 2
        made = TreeNode(values[mid])
        made.left = build_range(lo, mid)
        made.right = build_range(mid + 1, hi)
        return made

    return build_range(0, len(values))
