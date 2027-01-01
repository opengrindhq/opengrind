def count_partitions(s: str) -> int:
    MOD = 10**9 + 7
    n = len(s)
    total = 0
    for d in range(1, 27):
        # f[i]: cuts of the first i characters where every piece has exactly d distinct characters.
        f = [0] * (n + 1)
        f[0] = 1
        for i in range(1, n + 1):
            for j in range(i):
                # The last piece is s[j:i]. Count its distinct characters from scratch.
                distinct = len(set(s[j:i]))
                if distinct == d:
                    f[i] = (f[i] + f[j]) % MOD
        total = (total + f[n]) % MOD
    return total
