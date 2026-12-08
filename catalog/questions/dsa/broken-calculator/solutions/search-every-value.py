from collections import deque


def broken_calc(start_value: int, target: int) -> int:
    limit = 2 * max(start_value, target)
    dist = {start_value: 0}
    queue = deque([start_value])
    while queue:
        value = queue.popleft()
        if value == target:
            return dist[value]
        for nxt in (value * 2, value - 1):
            if 0 <= nxt <= limit and nxt not in dist:
                dist[nxt] = dist[value] + 1
                queue.append(nxt)
    return -1
