def array_nesting(nums: list[int]) -> int:
    n = len(nums)
    passed = [False] * n
    best = 0
    for start in range(n):
        if passed[start]:
            continue
        size = 0
        x = start
        while not passed[x]:
            passed[x] = True
            size += 1
            x = nums[x]
        best = max(best, size)
    return best
