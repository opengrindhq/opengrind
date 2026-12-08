from bisect import bisect_left


def full_bloom_flowers(flowers, people):
    # Wrong on purpose: a flower is counted only once the day is after its first day.
    starts = sorted(start for start, _ in flowers)
    ends = sorted(end for _, end in flowers)
    return [bisect_left(starts, t) - bisect_left(ends, t) for t in people]
