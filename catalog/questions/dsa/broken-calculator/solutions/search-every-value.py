from collections import deque


def broken_calc(start_value: int, target: int) -> int:
    # No shortest route climbs past twice the larger number, so the search stops there.
    limit = 2 * max(start_value, target)
    dist = {start_value: 0}
    queue = deque([start_value])
    while queue:
        value = queue.popleft()
        presses = dist[value]
        if value == target:
            return presses
        doubled = value * 2
        lowered = value - 1
        for nxt in (doubled, lowered):
            if 0 <= nxt <= limit and nxt not in dist:
                dist[nxt] = presses + 1
                queue.append(nxt)
    return -1
