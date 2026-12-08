from collections import deque


def deepest_leaves_sum(root):
    # Wrong on purpose: returns the value of the last node reached, not the sum of the deepest level.
    queue = deque([root])
    last = root
    while queue:
        last = queue.popleft()
        for child in (last.left, last.right):
            if child is not None:
                queue.append(child)
    return last.val
