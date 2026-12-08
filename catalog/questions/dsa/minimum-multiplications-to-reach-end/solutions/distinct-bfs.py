from collections import deque


def min_multiplications(arr: list[int], start: int, end: int) -> int:
    if start == end:
        return 0
    multipliers = sorted(set(arr))
    dist = [-1] * 100000
    dist[start] = 0
    queue = deque([start])
    while queue:
        value = queue.popleft()
        for m in multipliers:
            nxt = value * m % 100000
            if dist[nxt] == -1:
                dist[nxt] = dist[value] + 1
                if nxt == end:
                    return dist[nxt]
                queue.append(nxt)
    return -1
