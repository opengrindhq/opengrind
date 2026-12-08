"""Any balanced tree with the same values is correct, so this checks the shape and the values rather than matching
one tree. The answer must hold exactly the input's values, in binary search order, and at every node the heights
of the two subtrees must differ by at most 1 (an empty subtree has height 0)."""


def _from_level_order(levels):
    """Level-order list (None for a missing child) -> [value, left, right] nodes, or None if empty."""
    if not levels or levels[0] is None:
        return None
    root = [levels[0], None, None]
    queue, head, i = [root], 0, 1
    while head < len(queue) and i < len(levels):
        node = queue[head]
        head += 1
        for side in (1, 2):
            if i < len(levels) and levels[i] is not None:
                node[side] = [levels[i], None, None]
                queue.append(node[side])
            i += 1
    return root


def check(args, expected, actual):
    if not isinstance(actual, list):
        return False
    if any(v is not None and (not isinstance(v, int) or isinstance(v, bool)) for v in actual):
        return False
    given = sorted(v for v in args["root"] if v is not None)
    root = _from_level_order(actual)
    if root is None:
        return not given
    # In-order values of a tree come out sorted exactly when it is a binary search tree.
    ordered, stack, node = [], [], root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node[1]
        node = stack.pop()
        ordered.append(node[0])
        node = node[2]
    if ordered != given:
        return False
    # Heights from the bottom up, without recursion, so a long chain cannot overflow the stack.
    order, stack = [], [root]
    while stack:
        node = stack.pop()
        order.append(node)
        for child in (node[1], node[2]):
            if child is not None:
                stack.append(child)
    height = {}
    for node in reversed(order):
        left = height[id(node[1])] if node[1] is not None else 0
        right = height[id(node[2])] if node[2] is not None else 0
        if abs(left - right) > 1:
            return False
        height[id(node)] = 1 + max(left, right)
    return True
