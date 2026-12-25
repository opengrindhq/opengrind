from collections import deque


def construct_bst_inorder(level_order: list[int]) -> list[int]:
    # Wrong on purpose: a value is checked only against its parent, not against the range set by all the nodes above.
    n = len(level_order)
    left = [-1] * n
    right = [-1] * n
    slots = deque([(-1, 0)])
    root = -1
    for i, v in enumerate(level_order):
        while True:
            parent, side = slots.popleft()
            if parent == -1 or (side == 0 and v < level_order[parent]) or (side == 1 and v > level_order[parent]):
                break
        if parent == -1:
            root = i
        elif side == 0:
            left[parent] = i
        else:
            right[parent] = i
        slots.append((i, 0))
        slots.append((i, 1))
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
