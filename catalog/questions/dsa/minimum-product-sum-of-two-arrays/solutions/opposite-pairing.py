def min_product_sum(a: list[int], b: list[int]) -> int:
    # Only which values meet matters, so b's values can be paired in sorted order without changing b.
    small_first = sorted(a)
    large_first = sorted(b, reverse=True)
    return sum(x * y for x, y in zip(small_first, large_first))
