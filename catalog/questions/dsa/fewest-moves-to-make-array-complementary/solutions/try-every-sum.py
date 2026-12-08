def min_moves(nums: list[int], limit: int) -> int:
    n = len(nums)
    best = None
    for total in range(2, 2 * limit + 1):
        cost = 0
        for i in range(n // 2):
            a, b = nums[i], nums[n - 1 - i]
            if a + b == total:
                continue
            cost += 1 if min(a, b) + 1 <= total <= max(a, b) + limit else 2
        if best is None or cost < best:
            best = cost
    return best
