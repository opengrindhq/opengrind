def min_moves(nums: list[int], limit: int) -> int:
    # Wrong on purpose: a pair that already adds up to the total still counts one move.
    n = len(nums)
    pairs = n // 2
    gain = [0] * (2 * limit + 2)
    for i in range(pairs):
        a, b = nums[i], nums[n - 1 - i]
        gain[min(a, b) + 1] += 1
        gain[max(a, b) + limit + 1] -= 1
    best = None
    reachable = 0
    for total in range(2, 2 * limit + 1):
        reachable += gain[total]
        cost = 2 * pairs - reachable
        if best is None or cost < best:
            best = cost
    return best
