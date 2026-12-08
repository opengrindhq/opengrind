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
        node = queue.popleft()
        for is_left in (True, False):
            if pos >= n:
                break
            if levels[pos] != -1:
                value.append(levels[pos])
                left.append(-1)
                right.append(-1)
                if is_left:
                    left[node] = len(value) - 1
                else:
                    right[node] = len(value) - 1
                queue.append(len(value) - 1)
            pos += 1
    out = []
    stack = []
    node = 0
    while stack or node != -1:
        while node != -1:
            stack.append(node)
            node = left[node]
        node = stack.pop()
        out.append(value[node])
        node = right[node]
    return out


def print_common_elements(tree1: list[int], tree2: list[int]) -> list[int]:
    xs = tree_in_order(tree1)
    ys = tree_in_order(tree2)
    i = 0
    j = 0
    common = []
    while i < len(xs) and j < len(ys):
        if xs[i] == ys[j]:
            common.append(xs[i])
            i += 1
            j += 1
        elif xs[i] < ys[j]:
            i += 1
        else:
            j += 1
    return common
