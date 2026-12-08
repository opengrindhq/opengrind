def count_orders(n):
    # Wrong on purpose: the factorial is reduced modulo 10^9 + 7 before it is divided by 2^n.
    MOD = 10**9 + 7
    fact = 1
    for i in range(1, 2 * n + 1):
        fact = fact * i % MOD
    return fact // 2**n
