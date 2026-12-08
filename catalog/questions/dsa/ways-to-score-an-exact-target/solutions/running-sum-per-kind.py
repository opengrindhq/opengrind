def ways_to_reach_target(target: int, types: list[list[int]]) -> int:
    MOD = 10**9 + 7
    ways = [0] * (target + 1)  # ways[t]: ways to score exactly t using the kinds so far
    ways[0] = 1
    for count, marks in types:
        new = [0] * (target + 1)
        for t in range(target + 1):
            new[t] = ways[t]
            if t >= marks:
                new[t] += new[t - marks]
            # Drop the old ways that would need more than `count` questions of this kind.
            if t >= (count + 1) * marks:
                new[t] -= ways[t - (count + 1) * marks]
            new[t] %= MOD
        ways = new
    return ways[target]
