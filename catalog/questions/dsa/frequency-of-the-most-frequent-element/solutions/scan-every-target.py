def max_frequency(nums: list[int], k: int) -> int:
    values = sorted(nums)
    best = 0
    for right, target in enumerate(values):
        cost = 0
        size = 0
        for left in range(right, -1, -1):
            # values[left] joins the group: it needs this many steps to reach the target.
            cost += target - values[left]
            if cost > k:
                break
            size = right - left + 1
        best = max(best, size)
    return best
