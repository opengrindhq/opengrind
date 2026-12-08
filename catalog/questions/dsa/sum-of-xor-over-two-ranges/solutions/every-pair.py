def xor_sum(a: int, b: int, c: int, d: int) -> int:
    total = 0
    for i in range(a, b + 1):
        for j in range(c, d + 1):
            total += i ^ j
    return total % 1_000_000_007
