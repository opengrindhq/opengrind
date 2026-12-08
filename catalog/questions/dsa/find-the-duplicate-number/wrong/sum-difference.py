def find_duplicate(nums: list[int]) -> int:
    # Wrong on purpose: the missing-number sum trick. It only works when the repeat appears exactly twice.
    n = len(nums) - 1
    return sum(nums) - n * (n + 1) // 2
