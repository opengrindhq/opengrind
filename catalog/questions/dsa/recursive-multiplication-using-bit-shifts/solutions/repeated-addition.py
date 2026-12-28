def multiply_mod(m: int, n: int) -> int:
    MOD = 1000000007
    total = 0
    for used in range(n):
        total = (total + m) % MOD
    return total
