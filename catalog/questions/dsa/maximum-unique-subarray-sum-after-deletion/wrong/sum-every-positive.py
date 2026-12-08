def max_sum(nums: list[int]) -> int:
    # Wrong on purpose: adds every positive element, so a repeated value is counted each time.
    best = max(nums)
    if best <= 0:
        return best
    return sum(value for value in nums if value > 0)
