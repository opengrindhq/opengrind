import bisect


def smallest_range(nums: list[list[int]]) -> list[int]:
    lows = sorted({value for row in nums for value in row})
    best = None
    for low in lows:
        # In each list, pick the first number at low or above.
        picks = []
        for i, row in enumerate(nums):
            at = bisect.bisect_left(row, low)
            if at == len(row):
                break
            picks.append(row[at])
        if len(picks) < len(nums):
            continue
        high = max(picks)
        width = high - low
        if best is None or (width, low) < (best[0], best[1]):
            best = (width, low, high)
    return [best[1], best[2]]
