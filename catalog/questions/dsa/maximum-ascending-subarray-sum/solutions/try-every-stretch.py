def max_ascending_sum(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for start in range(n):
        for end in range(start, n):
            rising = all(nums[k] < nums[k + 1] for k in range(start, end))
            if rising:
                total = sum(nums[start:end + 1])
                best = max(best, total)
    return best
