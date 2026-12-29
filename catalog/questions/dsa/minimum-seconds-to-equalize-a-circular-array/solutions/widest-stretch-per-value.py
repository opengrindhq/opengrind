def minimum_seconds(nums: list[int]) -> int:
    n = len(nums)
    positions = {}
    for i, x in enumerate(nums):
        positions.setdefault(x, []).append(i)
    best = None
    for value, where in positions.items():
        # The stretch across the join: from the last copy round to the first, whose slot counts as `n` further on.
        left, right = where[-1], where[0] + n
        gap = right - left
        widest = gap
        # The stretches between neighbouring copies.
        for left, right in zip(where, where[1:]):
            gap = right - left
            widest = max(widest, gap)
        # The widest stretch fills from both ends, so its slowest slot waits half the steps, rounded down.
        seconds = widest // 2
        best = seconds if best is None else min(best, seconds)
    return best
