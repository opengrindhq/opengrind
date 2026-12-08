def count_bad_pairs(nums: list[int]) -> int:
    seen = {}  # how many earlier positions had each value of nums[i] - i
    good = 0
    for i, x in enumerate(nums):
        key = x - i
        good += seen.get(key, 0)
        seen[key] = seen.get(key, 0) + 1
    n = len(nums)
    return n * (n - 1) // 2 - good
