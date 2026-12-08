import bisect


def smallest_range(nums: list[list[int]]) -> list[int]:
    # Wrong on purpose: only the first list's values are tried as the bottom of the range.
    best = None
    for low in nums[0]:
        high = low
        for row in nums:
            at = bisect.bisect_left(row, low)
            if at == len(row):
                break
            high = max(high, row[at])
        else:
            candidate = (high - low, low, high)
            if best is None or candidate < best:
                best = candidate
    return [best[1], best[2]] if best else []
