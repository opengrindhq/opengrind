def min_removal(nums: list[int]) -> int:
    n = len(nums)
    last = {}  # value -> the last position it appears at
    for i, v in enumerate(nums):
        last[v] = i
    start = n
    seen = set()
    while start > 0 and nums[start - 1] not in seen:
        start -= 1
        seen.add(nums[start])
    # nums[start:] is the longest back with no repeat. Cutting everything before it works.
    best = start
    j = start  # the back that stays starts at j
    required = 0
    seen = set()
    for p in range(1, n + 1):
        v = nums[p - 1]  # the front that stays is the first p values
        if v in seen:
            break
        seen.add(v)
        last_copy = last[v]
        required = max(required, last_copy + 1)  # the back must start past every copy of a front value
        j = max(start, required, p)
        removed = j - p
        best = min(best, removed)
    return best
