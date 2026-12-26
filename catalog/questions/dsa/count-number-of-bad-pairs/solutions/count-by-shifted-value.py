def count_bad_pairs(nums: list[int]) -> int:
    n = len(nums)
    total = n * (n - 1) // 2
    seen = {}  # how many earlier positions had each key
    good = 0
    for i, value in enumerate(nums):
        key = value - i
        before = seen.get(key, 0)
        good += before
        seen[key] = before + 1
    return total - good
