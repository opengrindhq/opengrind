def count_bad_pairs(nums: list[int]) -> int:
    seen = set()
    good = 0
    for i, x in enumerate(nums):
        key = x - i
        if key in seen:
            good += 1
        seen.add(key)
    n = len(nums)
    return n * (n - 1) // 2 - good
