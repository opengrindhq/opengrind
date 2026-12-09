def min_product_sum(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: right pairing, but the total is kept in a 32-bit int, as in int total = 0.
    small_first = sorted(a)
    large_first = sorted(b, reverse=True)
    total = 0
    for x, y in zip(small_first, large_first):
        total = (total + x * y + 2**31) % 2**32 - 2**31
    return total
