def count_at_most(days: list[int], t: int) -> int:
    """How many of the sorted days are at or before t."""
    lo, hi = 0, len(days)  # days before lo count, days from hi on don't
    while lo < hi:
        mid = (lo + hi) // 2
        if days[mid] <= t:
            lo = mid + 1
        else:
            hi = mid
    return lo


def count_below(days: list[int], t: int) -> int:
    """How many of the sorted days are before t."""
    lo, hi = 0, len(days)
    while lo < hi:
        mid = (lo + hi) // 2
        if days[mid] < t:
            lo = mid + 1
        else:
            hi = mid
    return lo


def full_bloom_flowers(flowers: list[list[int]], people: list[int]) -> list[int]:
    starts = sorted(start for start, _ in flowers)
    ends = sorted(end for _, end in flowers)
    answer = []
    for t in people:
        started = count_at_most(starts, t)
        ended = count_below(ends, t)  # a flower that ends on day t is still in bloom
        in_bloom = started - ended
        answer.append(in_bloom)
    return answer
