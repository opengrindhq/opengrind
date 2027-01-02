def max_frequency(nums: list[int], k: int) -> int:
    total = nums.count(k)
    best = total
    values = set(nums) - {k}  # the values worth turning into k
    for start in range(len(nums)):
        counts = [0] * 101
        start_best = 0  # the most copies of k any block from this start leaves
        for end in range(start, len(nums)):
            counts[nums[end]] += 1
            for v in values:
                start_best = max(start_best, total - counts[k] + counts[v])
        best = max(best, start_best)
    return best
