def min_element(nums: list[int]) -> int:
    # Wrong on purpose: only the last two digits are added.
    return min(n % 10 + (n // 10) % 10 for n in nums)
