def number_of_permutations(n: int, requirements: list[list[int]]) -> int:
    # Wrong on purpose: the value at position i has only i values before it, but is allowed to add i + 1 inversions.
    MOD = 10**9 + 7
    cap = max(cnt for _, cnt in requirements)
    required = [-1] * n
    for end, cnt in requirements:
        required[end] = cnt
    ways = [1] + [0] * cap
    for i in range(n):
        fresh = [0] * (cap + 1)
        for t in range(cap + 1):
            low = max(0, t - (i + 1))
            if required[i] < 0 or t == required[i]:
                fresh[t] = sum(ways[low:t + 1]) % MOD
        ways = fresh
    return sum(ways) % MOD
