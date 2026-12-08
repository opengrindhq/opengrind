from collections import deque


def minimum_jumps(forbidden: list[int], a: int, b: int, x: int) -> int:
    # Wrong on purpose: only forward landings are checked against the forbidden spots.
    limit = 6000
    banned = set(forbidden)
    seen = {(0, False)}
    queue = deque([(0, False, 0)])
    while queue:
        pos, came_back, steps = queue.popleft()
        if pos == x:
            return steps
        moves = []
        if pos + a <= limit:
            moves.append((pos + a, False))
        if pos - b >= 0 and not came_back:
            moves.append((pos - b, True))
        for nxt, backward in moves:
            if not backward and nxt in banned:
                continue
            if (nxt, backward) in seen:
                continue
            seen.add((nxt, backward))
            queue.append((nxt, backward, steps + 1))
    return -1
