def min_moves(nums: list[int], limit: int) -> int:
    n = len(nums)
    pairs = n // 2
    # gain[t] is the change in how many pairs can reach total t with one move; exact[t] counts pairs already at t.
    gain = [0] * (2 * limit + 2)
    exact = [0] * (2 * limit + 2)
    for i in range(pairs):
        a, b = nums[i], nums[n - 1 - i]
        gain[min(a, b) + 1] += 1
        gain[max(a, b) + limit + 1] -= 1
        exact[a + b] += 1
    best = 2 * pairs
    reachable = 0
    for total in range(2, 2 * limit + 1):
        reachable += gain[total]
        # Every pair costs 2, one less if one move can reach the total, and one less again if it already makes it.
        best = min(best, 2 * pairs - reachable - exact[total])
    return best
