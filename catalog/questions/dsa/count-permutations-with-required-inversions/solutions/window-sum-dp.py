def number_of_permutations(n: int, requirements: list[list[int]]) -> int:
    MOD = 10**9 + 7
    cap = max(cnt for _, cnt in requirements)
    # required[e] is the inversion count the values up to position e must have, or -1 when no requirement ends there.
    required = [-1] * n
    for end, cnt in requirements:
        required[end] = cnt
    # One value alone has no inversions.
    if required[0] > 0:
        return 0
    first = [1] + [0] * cap
    # ways[t]: how many orders of the values so far have t inversions.
    ways = first
    for i in range(1, n):
        before = ways
        ways = [0] * (cap + 1)
        for t in range(cap + 1):
            # The value at position i adds between 0 and i inversions, so the values before it had from `low` to t.
            low = max(0, t - i)
            found = 0
            for earlier in range(low, t + 1):
                found += before[earlier]
            # Where a requirement ends, only its own count is kept.
            if required[i] < 0 or t == required[i]:
                ways[t] = found % MOD
    return sum(ways) % MOD
