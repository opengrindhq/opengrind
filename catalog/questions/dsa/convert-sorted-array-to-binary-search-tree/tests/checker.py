"""Many trees are right for the same input, so this checks the rules instead of one exact answer.
The answer must be a binary search tree that holds exactly the input values in order, and at every node
the heights of the two sides must differ by at most one. The answer arrives in level order with nulls for
missing children, as the tests store trees."""


def check(args, expected, actual):
    nums = args["nums"]
    if not isinstance(actual, list) or not actual or actual[0] is None:
        return False

    # Rebuild the tree: each present node takes the next two entries as its children, in order.
    vals = [actual[0]]
    left = [None]
    right = [None]
    queue = [0]
    pos = 1
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        for side in (0, 1):
            v = actual[pos] if pos < len(actual) else None
            pos += 1
            if v is not None:
                vals.append(v)
                left.append(None)
                right.append(None)
                child = len(vals) - 1
                if side == 0:
                    left[i] = child
                else:
                    right[i] = child
                queue.append(child)
    if any(x is not None for x in actual[pos:]):
        return False

    # The in-order walk must give the input values in order.
    order = []
    stack = []
    node = 0
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = left[node]
        node = stack.pop()
        order.append(vals[node])
        node = right[node]
    if order != nums:
        return False

    # Heights, children first (they come later in the queue), and the balance rule at every node.
    height = [0] * len(vals)
    for i in reversed(queue):
        lh = height[left[i]] if left[i] is not None else 0
        rh = height[right[i]] if right[i] is not None else 0
        if abs(lh - rh) > 1:
            return False
        height[i] = 1 + max(lh, rh)
    return True
