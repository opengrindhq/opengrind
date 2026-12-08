def minimum_increments(nums, target):
    used = [False] * len(nums)
    total = 0
    for goal in target:
        best = None
        for i, value in enumerate(nums):
            if used[i]:
                continue
            cost = (-value) % goal
            if best is None or cost < best[0]:
                best = (cost, i)
        used[best[1]] = True
        total += best[0]
    return total
