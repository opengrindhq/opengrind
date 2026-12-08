def count_good_arrays(n, m, k):
    MOD = 10**9 + 7
    # ways = (n-1)! / (k! * (n-1-k)!), with the division done by a modular inverse.
    top = 1
    for i in range(2, n):
        top = top * i % MOD
    bottom = 1
    for i in range(2, k + 1):
        bottom = bottom * i % MOD
    for i in range(2, n - k):
        bottom = bottom * i % MOD
    ways = top * pow(bottom, MOD - 2, MOD) % MOD
    return ways * m % MOD * pow(m - 1, n - 1 - k, MOD) % MOD
