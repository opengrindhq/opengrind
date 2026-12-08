def minimum_seconds(nums: list[int]) -> int:
    # Wrong on purpose: a value's stretches are measured left to right only, so the stretch from its last copy round to its first is never counted.
    n = len(nums)
    positions = {}
    for i, x in enumerate(nums):
        positions.setdefault(x, []).append(i)
    best = None
    for where in positions.values():
        if len(where) == 1:
            widest = n
        else:
            widest = max(b - a for a, b in zip(where, where[1:]))
        seconds = widest // 2
        best = seconds if best is None else min(best, seconds)
    return best
