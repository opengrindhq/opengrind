def minimum_seconds(nums: list[int]) -> int:
    n = len(nums)
    positions = {}
    for i, x in enumerate(nums):
        positions.setdefault(x, []).append(i)
    best = None
    for where in positions.values():
        # The stretch from the last copy round the circle back to the first, then the stretches between copies.
        widest = where[0] + n - where[-1]
        for a, b in zip(where, where[1:]):
            widest = max(widest, b - a)
        # A stretch of `widest` steps holds `widest - 1` other slots, which fill from both ends: ceil((widest - 1) / 2).
        seconds = widest // 2
        best = seconds if best is None else min(best, seconds)
    return best
