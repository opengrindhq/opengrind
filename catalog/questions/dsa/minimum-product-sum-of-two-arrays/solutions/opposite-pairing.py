def min_product_sum(a: list[int], b: list[int]) -> int:
    # Only which values meet matters, so work on sorted copies and leave b as given.
    small_first = sorted(a)
    large_first = sorted(b, reverse=True)
    total = 0
    for i in range(len(small_first)):
        product = small_first[i] * large_first[i]
        total += product
    return total
