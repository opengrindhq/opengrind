def ways_to_reach_target(target: int, types: list[list[int]]) -> int:
    # Wrong on purpose: every kind can be used any number of times, so the count limit is ignored.
    MOD = 10**9 + 7
    ways = [0] * (target + 1)
    ways[0] = 1
    for _count, marks in types:
        for t in range(marks, target + 1):
            ways[t] = (ways[t] + ways[t - marks]) % MOD
    return ways[target]
