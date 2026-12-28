def ways_to_reach_target(target: int, types: list[list[int]]) -> int:
    MOD = 10**9 + 7
    start = [1] + [0] * target  # before any kind: one way to score 0, by solving nothing
    ways = start
    for count, marks in types:
        before = ways  # before[t]: ways to score exactly t with the kinds already handled
        ways = [0] * (target + 1)  # ways[t]: the same, with this kind as well
        for t in range(target + 1):
            skip = before[t]  # solve none of this kind
            back = t - marks
            ready = ways[back] if back >= 0 else 0  # solve one more on top of every way to score `back`
            # Drop the old ways that would need more than `count` questions of this kind.
            far = t - (count + 1) * marks
            over = before[far] if far >= 0 else 0
            ways[t] = (skip + ready - over) % MOD
    return ways[target]
