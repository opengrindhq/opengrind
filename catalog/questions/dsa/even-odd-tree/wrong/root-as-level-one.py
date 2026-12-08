from collections import deque


def is_even_odd_tree(root):
    row = deque([root])
    level = 1  # wrong: the root is level 0
    while row:
        prev = None
        below = deque()
        for _ in range(len(row)):
            node = row.popleft()
            v = node.val
            if level % 2 == 0:
                if v % 2 == 0 or (prev is not None and v <= prev):
                    return False
            else:
                if v % 2 == 1 or (prev is not None and v >= prev):
                    return False
            prev = v
            if node.left is not None:
                below.append(node.left)
            if node.right is not None:
                below.append(node.right)
        row = below
        level += 1
    return True
