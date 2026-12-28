def xor_sum(a: int, b: int, c: int, d: int) -> int:
    MOD = 1_000_000_007
    total = 0
    for i in range(a, b + 1):
        for j in range(c, d + 1):
            value = i ^ j
            total += value
    return total % MOD
