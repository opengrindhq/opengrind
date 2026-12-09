def min_product_sum(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: sorts both arrays the same way, which pairs big with big.
    return sum(x * y for x, y in zip(sorted(a), sorted(b)))
