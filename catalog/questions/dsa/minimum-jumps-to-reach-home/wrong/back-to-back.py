from collections import deque


def minimum_jumps(forbidden: list[int], a: int, b: int, x: int) -> int:
    # Wrong on purpose: two backward jumps in a row are allowed.
    limit = 6000
    banned = set(forbidden)
    seen = {0}
    queue = deque([(0, 0)])
    while queue:
        pos, steps = queue.popleft()
        if pos == x:
            return steps
        for nxt in (pos + a, pos - b):
            if nxt < 0 or nxt > limit or nxt in banned or nxt in seen:
                continue
            seen.add(nxt)
            queue.append((nxt, steps + 1))
    return -1
