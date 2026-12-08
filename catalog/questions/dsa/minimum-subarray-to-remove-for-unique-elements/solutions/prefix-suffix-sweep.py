def min_removal(nums: list[int]) -> int:
    n = len(nums)
    last = {}
    for i, v in enumerate(nums):
        last[v] = i
    start = n
    seen = set()
    while start > 0 and nums[start - 1] not in seen:
        start -= 1
        seen.add(nums[start])
    best = start
    required = 0
    seen = set()
    for p in range(1, n + 1):
        v = nums[p - 1]
        if v in seen:
            break
        seen.add(v)
        required = max(required, last[v] + 1)
        j = max(start, required, p)
        best = min(best, j - p)
    return best
