def min_changes(nums: list[int], k: int) -> int:
    n = len(nums)
    pairs = n // 2
    # reach_count[r]: pairs that one change can bring to any gap up to r. gap_count[g]: pairs already at gap g.
    reach_count = [0] * (k + 1)
    gap_count = [0] * (k + 1)
    for i in range(pairs):
        low, high = sorted((nums[i], nums[n - 1 - i]))
        # Changing one value can give the gap X when X <= high (move the low value) or X <= k - low (move the high value).
        reach_count[max(high, k - low)] += 1
        gap_count[high - low] += 1
    best = 2 * pairs
    reachable = 0  # pairs that one change can bring to the target x, counted down from k
    for x in range(k, -1, -1):
        reachable += reach_count[x]
        # A pair costs 0 at gap x, 1 when one change reaches x, and 2 otherwise.
        best = min(best, 2 * pairs - reachable - gap_count[x])
    return best
