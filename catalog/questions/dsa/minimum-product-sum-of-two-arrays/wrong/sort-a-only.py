def min_product_sum(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: hands out a's values smallest first to b's positions in their given order.
    return sum(x * y for x, y in zip(sorted(a), b))
