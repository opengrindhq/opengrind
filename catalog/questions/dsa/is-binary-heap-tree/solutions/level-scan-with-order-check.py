from collections import deque


def is_heap(root):
    if root is None:
        return True
    queue = deque([root])
    gap = False
    is_max = True
    is_min = True
    while queue:
        node = queue.popleft()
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
            queue.append(child)
    return is_max or is_min
