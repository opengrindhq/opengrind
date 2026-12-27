from collections import deque


def minimum_one_bit_operations(n):
    steps = {n: 0}
    queue = deque([n])
    while queue:
        value = queue.popleft()
        moves = steps[value]
        if value == 0:
            return moves
        lowest = value & -value
        first = value ^ 1  # flip bit 0
        second = value ^ (lowest << 1)  # flip the bit just above the lowest 1
        for nxt in (first, second):
            if nxt not in steps:
                steps[nxt] = moves + 1
                queue.append(nxt)
    return -1
