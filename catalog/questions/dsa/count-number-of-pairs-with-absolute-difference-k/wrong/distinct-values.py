def count_k_difference(nums: list[int], k: int) -> int:
    # Wrong on purpose: each value is counted once, however many copies there are.
    distinct = set(nums)
    return sum(1 for v in distinct if v + k in distinct)
