from itertools import count


def deepest_right_leaf(tree):
    best = -1
    for depth in count():
        reached = []
        stack = [(tree, 0, False)]
        while stack:
            node, d, is_right = stack.pop()
            if d == depth:
                reached.append(node)
                # Every walk goes one level deeper, left to right, so a right leaf found now beats the one before it.
                if is_right and node.left is None and node.right is None:
                    best = node.val
            else:
                # The right child goes on first, so the left one comes off first.
                if node.right is not None:
                    stack.append((node.right, d + 1, True))
                if node.left is not None:
                    stack.append((node.left, d + 1, False))
        # No node is this deep, so every level has been searched.
        if not reached:
            return best
