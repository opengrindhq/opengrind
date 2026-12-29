from collections import deque


def contains_value(tree: list[int], x: int) -> bool:
    queue = deque([0])
    next_entry = 1
    while queue:
        i = queue.popleft()
        value = tree[i]
        if value == x:
            return True
        left = next_entry
        right = next_entry + 1
        next_entry += 2
        for child in (left, right):
            if child < len(tree) and tree[child] != -1:
                queue.append(child)
    return False
