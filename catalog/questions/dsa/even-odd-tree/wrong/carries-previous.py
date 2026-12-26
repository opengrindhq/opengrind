from collections import deque


def is_even_odd_tree(root):
    below = deque([root])
    level = -1
    prev = None  # wrong: set once, so it is carried from one level into the next
    while below:
        row, below = below, deque()
        level += 1
        wants_odd = level % 2 == 0  # level 0 holds odd values, level 1 even ones, and so on
        for i in range(len(row)):
            node = row.popleft()
            value = node.val
            if wants_odd:
                if value % 2 == 0 or (prev is not None and value <= prev):
                    return False
            else:
                if value % 2 == 1 or (prev is not None and value >= prev):
                    return False
            prev = value
            if node.left is not None:
                below.append(node.left)
            if node.right is not None:
                below.append(node.right)
    return True
