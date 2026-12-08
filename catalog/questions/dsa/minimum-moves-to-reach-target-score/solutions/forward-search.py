from collections import deque


def min_moves(target: int, max_doubles: int) -> int:
    start = (1, 0)
    dist = {start: 0}
    queue = deque([start])
    while queue:
        value, used = queue.popleft()
        if value == target:
            return dist[(value, used)]
        nxt = []
        if value + 1 <= target:
            nxt.append((value + 1, used))
        if used < max_doubles and value * 2 <= target:
            nxt.append((value * 2, used + 1))
        for state in nxt:
            if state not in dist:
                dist[state] = dist[(value, used)] + 1
                queue.append(state)
    return -1
