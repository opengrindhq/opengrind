def minimum_cost(nums: list[int], k: int, dist: int) -> int:
    n = len(nums)
    need = k - 1
    best = None
    for left in range(1, n - dist):
        right = left + dist
        # Any `need` positions from left to right are allowed starts, so take the cheapest.
        window = sorted((nums[i], i) for i in range(left, right + 1))
        cost = sum(value for value, i in window[:need])
        if best is None or cost < best:
            best = cost
    total = nums[0] + best
    return total
