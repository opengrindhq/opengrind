from collections import deque


def minimum_jumps(forbidden: list[int], a: int, b: int, x: int) -> int:
    # Spots above this are never needed: every input value is at most 2000.
    limit = 6000
    banned = set(forbidden)
    # jumps[back][spot]: fewest jumps to land on spot. back is 1 when the last jump went backward.
    jumps = [{0: 0}, {}]
    queue = deque([(0, 0)])
    while queue:
        spot, back = queue.popleft()
        steps = jumps[back][spot]
        next_steps = steps + 1
        ahead = spot + a
        behind = spot - b
        if spot == x:
            return steps
        if ahead <= limit and ahead not in banned and ahead not in jumps[0]:
            jumps[0][ahead] = next_steps
            queue.append((ahead, 0))
        if back == 0 and behind >= 0 and behind not in banned and behind not in jumps[1]:
            jumps[1][behind] = next_steps
            queue.append((behind, 1))
    return -1
