def contains_nearby_almost_duplicate(nums: list[int], index_diff: int, value_diff: int) -> bool:
    # Wrong on purpose: only neighbours in sorted value order are compared.
    pairs = sorted((x, i) for i, x in enumerate(nums))
    for (a, i), (b, j) in zip(pairs, pairs[1:]):
        if b - a <= value_diff and abs(i - j) <= index_diff:
            return True
    return False
