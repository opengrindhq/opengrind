def min_removal(nums: list[int]) -> int:
    # Wrong on purpose: the clean front and the clean back are each checked alone, never against each other.
    n = len(nums)
    start = n
    seen = set()
    while start > 0 and nums[start - 1] not in seen:
        start -= 1
        seen.add(nums[start])
    best = start
    seen = set()
    for p in range(1, n + 1):
        if nums[p - 1] in seen:
            break
        seen.add(nums[p - 1])
        best = min(best, max(start, p) - p)
    return best
