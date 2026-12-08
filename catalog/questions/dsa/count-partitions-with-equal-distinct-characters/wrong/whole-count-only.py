def count_partitions(s: str) -> int:
    # Wrong on purpose: only counts cuts where every piece matches the distinct count of the whole string.
    MOD = 10**9 + 7
    n = len(s)
    target = len(set(s))
    f = [0] * (n + 1)
    f[0] = 1
    for i in range(1, n + 1):
        for j in range(i):
            if len(set(s[j:i])) == target:
                f[i] = (f[i] + f[j]) % MOD
    return f[n]
