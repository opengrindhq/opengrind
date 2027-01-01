# States: 0 nothing useful yet, 1 ends in 1, 2 ends in 10, 3 found 101.
# MOVES[state][bit] is the state after adding that bit.
MOVES = [[0, 1], [2, 1], [0, 3], [3, 3]]


def _count_ways(bits: int) -> list[list[int]]:
    # ways[k][s]: how many strings of k more bits take state s to found.
    ways = [[0] * 4 for _ in range(bits)]
    ways[0][3] = 1
    for k in range(1, bits):
        for s in range(4):
            ways[k][s] = ways[k - 1][MOVES[s][0]] + ways[k - 1][MOVES[s][1]]
    return ways


def _count_upto(n: int, ways: list[list[int]]) -> int:
    total = 0
    state = 0
    for i in range(len(ways) - 1, -1, -1):
        bit = (n >> i) & 1
        if bit == 1:
            # A 0 here makes a smaller number, so the i bits after it are free.
            branch = MOVES[state][0]
            added = ways[i][branch]
            total += added
        state = MOVES[state][bit]
    if state == 3:
        total += 1  # n itself
    return total


def count_pattern_matches(low: int, high: int) -> int:
    bits = 1
    while high >> bits > 0:
        bits += 1
    ways = _count_ways(bits)
    up_to_high = _count_upto(high, ways)
    below_low = _count_upto(low - 1, ways)
    return up_to_high - below_low
