def maximum_xor_product(a: int, b: int, n: int) -> int:
    best = 0
    for x in range(1 << n):
        best = max(best, (a ^ x) * (b ^ x))
    return best % (10**9 + 7)
