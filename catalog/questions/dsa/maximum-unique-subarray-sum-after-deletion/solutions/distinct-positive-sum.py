def max_sum(nums: list[int]) -> int:
    best = max(nums)
    if best <= 0:
        return best
    return sum({value for value in nums if value > 0})
