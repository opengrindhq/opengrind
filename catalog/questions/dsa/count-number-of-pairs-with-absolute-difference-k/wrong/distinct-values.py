def count_k_difference(nums: list[int], k: int) -> int:
    # Wrong on purpose: each value is kept once, however many copies there are.
    distinct = set(nums)
    pairs = 0
    for value in distinct:
        partner = value + k
        if partner in distinct:
            pairs += 1
    return pairs
