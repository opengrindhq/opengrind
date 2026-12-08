from collections import deque


def minimum_jumps(forbidden: list[int], a: int, b: int, x: int) -> int:
    # Spots above this are never needed: every input value is at most 2000.
    limit = 6000
    banned = set(forbidden)
    # A state is a spot plus whether the jump that reached it went backward.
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
            if nxt in banned or (nxt, backward) in seen:
                continue
            seen.add((nxt, backward))
            queue.append((nxt, backward, steps + 1))
    return -1
