from collections import deque


def minimum_operations_to_make_equal(x: int, y: int) -> int:
    # A multiple of 11 or 5 is never more than 10 steps up, so no best route climbs past this.
    limit = max(x, y) + 10
    dist = {x: 0}
    queue = deque([x])
    while queue:
        value = queue.popleft()
        ops = dist[value]
        if value == y:
            return ops
        reached = [value + 1, value - 1]
        if value % 11 == 0:
            reached.append(value // 11)
        if value % 5 == 0:
            reached.append(value // 5)
        for nxt in reached:
            if 1 <= nxt <= limit and nxt not in dist:
                dist[nxt] = ops + 1
                queue.append(nxt)
    return -1
