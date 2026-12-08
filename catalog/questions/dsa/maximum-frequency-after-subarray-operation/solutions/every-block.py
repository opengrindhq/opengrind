def max_frequency(nums: list[int], k: int) -> int:
    total = nums.count(k)
    best = total
    for start in range(len(nums)):
        counts = [0] * 101
        for end in range(start, len(nums)):
            counts[nums[end]] += 1
            for v in range(1, 101):
                if v != k:
                    best = max(best, total - counts[k] + counts[v])
    return best
