def number_of_permutations(n: int, requirements: list[list[int]]) -> int:
    # Wrong on purpose: only the requirement at the last end is enforced, the middle ones are forgotten.
    MOD = 10**9 + 7
    cap = max(cnt for _, cnt in requirements)
    required = [-1] * n
    for end, cnt in requirements:
        required[end] = cnt
    ways = [0] * (cap + 1)
    ways[0] = 1
    for i in range(n):
        prefix = [0] * (cap + 2)
        for t in range(cap + 1):
            prefix[t + 1] = (prefix[t] + ways[t]) % MOD
        fresh = [0] * (cap + 1)
        for t in range(cap + 1):
            low = max(0, t - i)
            fresh[t] = (prefix[t + 1] - prefix[low]) % MOD
        if i == n - 1 and required[i] >= 0:
            for t in range(cap + 1):
                if t != required[i]:
                    fresh[t] = 0
        ways = fresh
    return sum(ways) % MOD
