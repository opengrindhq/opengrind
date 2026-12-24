from collections import deque


def racecar(target: int) -> int:
    # Some shortest program stays within this limit, so the search can too, and it ends.
    limit = 2 * target + 1
    fewest = {1: {0: 0}}  # speed -> position -> instructions in the shortest program that gets there
    queue = deque([(0, 1, 0)])
    while queue:
        pos, speed, steps = queue.popleft()
        if pos == target:
            return steps
        moves = [
            (pos + speed, speed * 2),  # A
            (pos, -1 if speed > 0 else 1),  # R
        ]
        after = steps + 1
        for p, s in moves:
            if abs(p) <= limit and abs(s) <= limit and p not in fewest.setdefault(s, {}):
                fewest[s][p] = after
                queue.append((p, s, after))
    return -1
