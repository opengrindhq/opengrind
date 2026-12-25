from collections import deque


def construct_bst_inorder(level_order: list[int]) -> list[int]:
    n = len(level_order)
    left = [-1] * n
    right = [-1] * n
    # A slot is a place where a node may go: its parent, its side (0 left, 1 right), and the range (low, high), both ends left out.
    slots = deque([(-1, 0, float('-inf'), float('inf'))])
    root = -1
    for i, v in enumerate(level_order):
        while True:
            parent, side, low, high = slots.popleft()
            if low < v < high:
                break
        if parent == -1:
            root = i
        elif side == 0:
            left[parent] = i
        else:
            right[parent] = i
        slots.append((i, 0, low, v))
        slots.append((i, 1, v, high))
    out = []
    stack = []
    cur = root
    while stack or cur != -1:
        while cur != -1:
            stack.append(cur)
            cur = left[cur]
        cur = stack.pop()
        out.append(level_order[cur])
        cur = right[cur]
    return out
