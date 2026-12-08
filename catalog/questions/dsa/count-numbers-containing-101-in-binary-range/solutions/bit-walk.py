# States: 0 nothing useful yet, 1 ends in 1, 2 ends in 10, 3 found 101.
TRANSITIONS = [[0, 1], [2, 1], [0, 3], [3, 3]]
BITS = 60


def _count_upto(n: int) -> int:
    # ways[k][s]: how many strings of k more bits take state s to found.
    ways = [[0] * 4 for _ in range(BITS + 1)]
    ways[0][3] = 1
    for k in range(1, BITS + 1):
        for s in range(4):
            ways[k][s] = sum(ways[k - 1][TRANSITIONS[s][c]] for c in (0, 1))
    total = 0
    state = 0
    for i in range(BITS - 1, -1, -1):
        if (n >> i) & 1:
            total += ways[i][TRANSITIONS[state][0]]
            state = TRANSITIONS[state][1]
        else:
            state = TRANSITIONS[state][0]
    if state == 3:
        total += 1
    return total


def count_pattern_matches(low: int, high: int) -> int:
    return _count_upto(high) - _count_upto(low - 1)
