def value_after_k_seconds(n, k):
    MOD = 1000000007
    result = 1
    for i in range(1, k + 1):
        places = n - 1 + i
        inverse = pow(i, MOD - 2, MOD)  # multiplying by this divides by i, modulo MOD
        result = result * places % MOD * inverse % MOD
    return result
