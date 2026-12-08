from collections import deque


def minimum_one_bit_operations(n):
    steps = {n: 0}
    queue = deque([n])
    while queue:
        value = queue.popleft()
        if value == 0:
            return steps[value]
        moves = [value ^ 1]
        if value:
            lowest = value & -value
            moves.append(value ^ (lowest << 1))
        for nxt in moves:
            if nxt not in steps:
                steps[nxt] = steps[value] + 1
                queue.append(nxt)
    return -1
