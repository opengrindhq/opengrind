def ways_to_reach_target(target: int, types: list[list[int]]) -> int:
    MOD = 10**9 + 7
    start = [1] + [0] * target  # before any kind: one way to score 0, by solving nothing
    ways = start
    for count, marks in types:
        before = ways  # before[t]: ways to score exactly t with the kinds already handled
        ways = [0] * (target + 1)  # ways[t]: the same, with this kind as well
        for t in range(target + 1):
            fit = t // marks  # how many questions of this kind fit in t points
            most = min(count, fit)
            skip = before[t]  # solve none of this kind
            some = 0  # solve 1, 2, ... or `most` of this kind
            for used in range(1, most + 1):
                left = t - used * marks
                some += before[left]
            ways[t] = (skip + some) % MOD
    return ways[target]
