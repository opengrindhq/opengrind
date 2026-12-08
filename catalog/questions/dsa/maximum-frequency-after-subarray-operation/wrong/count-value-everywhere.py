def max_frequency(nums: list[int], k: int) -> int:
    # Wrong on purpose: every copy of the value counts, including the copies of k that the shifted block would lose.
    total = nums.count(k)
    best = total
    for v in set(nums):
        if v != k:
            best = max(best, total + nums.count(v))
    return best
