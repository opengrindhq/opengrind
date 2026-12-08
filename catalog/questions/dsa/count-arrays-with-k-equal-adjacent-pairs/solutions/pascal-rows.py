def count_good_arrays(n, m, k):
    MOD = 10**9 + 7
    row = [1]
    for _ in range(n - 1):
        row = [1] + [(row[i] + row[i + 1]) % MOD for i in range(len(row) - 1)] + [1]
    ways = row[k]
    return ways * m % MOD * pow(m - 1, n - 1 - k, MOD) % MOD
