def min_changes(nums: list[int], k: int) -> int:
    n = len(nums)
    pairs = n // 2
    gaps = []
    reaches = []
    for i in range(pairs):
        low, high = sorted((nums[i], nums[n - 1 - i]))
        gap = high - low
        keep_high = high  # keep the high value: the other can drop to 0, the widest gap this way
        keep_low = k - low  # keep the low value: the other can rise to k
        reach = max(keep_high, keep_low)  # one change makes any gap from 0 up to this
        gaps.append(gap)
        reaches.append(reach)
    best = 2 * pairs
    for x in range(k + 1):
        # A pair costs 0 when its gap is x already, 1 when one change can make x, and 2 otherwise.
        costs = [0 if gap == x else 1 if x <= reach else 2 for gap, reach in zip(gaps, reaches)]
        total = sum(costs)
        best = min(best, total)
    return best
