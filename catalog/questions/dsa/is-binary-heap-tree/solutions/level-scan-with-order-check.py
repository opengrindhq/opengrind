from collections import deque


def is_heap(root):
    if root is None:
        return True
    # Missing children wait here too, so the walk reads every gap in its place.
    pending = deque([root])
    gap = False
    is_max = is_min = True
    while pending:
        node = pending.popleft()
        if node is None:
            gap = True
            continue
        if gap:
            return False
        for child in (node.left, node.right):
            if child is not None:
                if node.val <= child.val:
                    is_max = False
                if node.val >= child.val:
                    is_min = False
            pending.append(child)
    return is_max or is_min
