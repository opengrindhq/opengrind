def maximize_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: adds the k largest starting values and never counts the value put back.
    return sum(sorted(nums, reverse=True)[:k])
