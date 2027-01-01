def number_of_permutations(n: int, requirements: list[list[int]]) -> int:
    MOD = 10**9 + 7
    cap = max(cnt for _, cnt in requirements)
    # required[e] is the inversion count the prefix ending at e must have, or -1 when no requirement ends there.
    required = [-1] * n
    for end, cnt in requirements:
        required[end] = cnt
    # ways[t]: how many ways the first few values can be placed so the prefix has t inversions.
    # Counts above the largest requirement can never drop back, so they are not kept.
    start = [1] + [0] * cap
    ways = start
    for i in range(n):
        # prefix[x] adds up the first x counts.
        # The value at position i adds between 0 and i inversions: the earlier values larger than it.
        prefix = [0] * (cap + 2)
        for t in range(cap + 1):
            prefix[t + 1] = (prefix[t] + ways[t]) % MOD
        fresh = [0] * (cap + 1)
        for t in range(cap + 1):
            low = max(0, t - i)
            whole = prefix[t + 1]
            cut = prefix[low]
            fresh[t] = (whole - cut) % MOD
        if required[i] >= 0:
            for t in range(cap + 1):
                if t != required[i]:
                    fresh[t] = 0
        ways = fresh
    return sum(ways) % MOD
