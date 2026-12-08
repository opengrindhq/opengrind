def maximize_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: every round takes the same largest value, as if the value put back were ignored.
    return max(nums) * k
