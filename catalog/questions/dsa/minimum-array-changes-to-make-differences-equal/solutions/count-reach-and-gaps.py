def min_changes(nums: list[int], k: int) -> int:
    n = len(nums)
    pairs = n // 2
    # reach_count[r]: pairs whose reach is r, the widest gap one change can make. gap_count[g]: pairs already at gap g.
    reach_count = [0] * (k + 1)
    gap_count = [0] * (k + 1)
    for i in range(pairs):
        low, high = sorted((nums[i], nums[n - 1 - i]))
        gap = high - low
        # Keep the high value and drop the other to 0, or keep the low value and raise the other to k.
        reach = max(high, k - low)
        reach_count[reach] += 1
        gap_count[gap] += 1
    most = 2 * pairs  # two changes for every pair
    best = most
    reachable = 0  # pairs whose reach is x or more, counted down from k
    for x in range(k, -1, -1):
        reachable += reach_count[x]
        # A pair that can reach x saves one change, and a pair already at x saves one more.
        cost = most - reachable - gap_count[x]
        best = min(best, cost)
    return best
