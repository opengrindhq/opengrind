def max_total_value(nums: list[int], k: int) -> int:
    # Wrong on purpose: only the first and last elements are compared.
    return k * abs(nums[-1] - nums[0])
