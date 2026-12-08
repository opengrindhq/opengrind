def maximum_xor_product(a: int, b: int, n: int) -> int:
    # Wrong on purpose: make the first result as large as the mask allows, and let the second one fall where it may.
    mask = 0
    for i in range(n):
        if ((a >> i) & 1) == 0:
            mask |= 1 << i
    return ((a ^ mask) * (b ^ mask)) % (10**9 + 7)
