from collections import deque


def is_same_tree(p, q):
    # Each entry is a pair of places: a node of p and the node in the same place in q.
    queue = deque([(p, q)])
    while queue:
        a, b = queue.popleft()
        if not a and not b:
            continue
        if not a or not b or a.val != b.val:
            return False
        queue.append((a.left, b.left))
        queue.append((a.right, b.right))
    return True
