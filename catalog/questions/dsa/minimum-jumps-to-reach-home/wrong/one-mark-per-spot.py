from collections import deque


def minimum_jumps(forbidden: list[int], a: int, b: int, x: int) -> int:
    # Wrong on purpose: a spot is taken once, whichever way the bug arrived.
    limit = 6000
    banned = set(forbidden)
    jumps = {0: 0}
    queue = deque([(0, 0)])
    while queue:
        spot, back = queue.popleft()
        steps = jumps[spot]
        next_steps = steps + 1
        ahead = spot + a
        behind = spot - b
        if spot == x:
            return steps
        if ahead <= limit and ahead not in banned and ahead not in jumps:
            jumps[ahead] = next_steps
            queue.append((ahead, 0))
        if back == 0 and behind >= 0 and behind not in banned and behind not in jumps:
            jumps[behind] = next_steps
            queue.append((behind, 1))
    return -1
