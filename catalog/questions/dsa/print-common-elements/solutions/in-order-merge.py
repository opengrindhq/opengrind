from collections import deque


def tree_in_order(levels: list[int]) -> list[int]:
    n = len(levels)
    if n == 0 or levels[0] == -1:
        return []
    value = [levels[0]]
    left = [-1]
    right = [-1]
    queue = deque([0])
    pos = 1
    while queue and pos < n:
        parent = queue.popleft()
        left_entry = levels[pos]
        right_entry = levels[pos + 1] if pos + 1 < n else -1
        if left_entry != -1:
            left[parent] = len(value)
            queue.append(len(value))
            value.append(left_entry)
            left.append(-1)
            right.append(-1)
        if right_entry != -1:
            right[parent] = len(value)
            queue.append(len(value))
            value.append(right_entry)
            left.append(-1)
            right.append(-1)
        pos += 2
    out = []
    stack = []
    node = 0
    while stack or node != -1:
        while node != -1:
            stack.append(node)
            node = left[node]
        node = stack.pop()
        current = value[node]
        out.append(current)
        node = right[node]
    return out


def print_common_elements(tree1: list[int], tree2: list[int]) -> list[int]:
    xs = tree_in_order(tree1)
    ys = tree_in_order(tree2)
    i = 0
    j = 0
    common = []
    while i < len(xs) and j < len(ys):
        a = xs[i]
        b = ys[j]
        if a == b:
            common.append(a)
            i += 1
            j += 1
        elif a < b:
            i += 1
        else:
            j += 1
    return common
