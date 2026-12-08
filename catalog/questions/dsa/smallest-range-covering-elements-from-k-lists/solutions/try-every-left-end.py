import bisect


def smallest_range(nums: list[list[int]]) -> list[int]:
    best = None
    for low in sorted({value for row in nums for value in row}):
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
    return [best[1], best[2]]
