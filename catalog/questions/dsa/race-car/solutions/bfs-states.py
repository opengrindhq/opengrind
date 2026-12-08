from collections import deque


def racecar(target: int) -> int:
    # Explore (position, speed) pairs, keeping positions and speeds within a band around the target.
    limit = 2 * target + 1
    seen = {(0, 1)}
    queue = deque([(0, 1, 0)])
    while queue:
        pos, speed, steps = queue.popleft()
        if pos == target:
            return steps
        moves = [
            (pos + speed, speed * 2),
            (pos, -1 if speed > 0 else 1),
        ]
        for p, s in moves:
            if abs(p) <= limit and abs(s) <= limit and (p, s) not in seen:
                seen.add((p, s))
                queue.append((p, s, steps + 1))
    return -1
