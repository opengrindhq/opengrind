def value_after_k_seconds(n, k):
    MOD = 1000000007
    result = 1
    for i in range(1, k + 1):
        result = result * (n - 1 + i) % MOD * pow(i, MOD - 2, MOD) % MOD
    return result
