def array_nesting(nums: list[int]) -> int:
    best = 0
    for start in range(len(nums)):
        seen = set()
        x = start
        while x not in seen:
            seen.add(x)
            x = nums[x]
        best = max(best, len(seen))
    return best
