from bisect import bisect_right


def full_bloom_flowers(flowers, people):
    # Wrong on purpose: a flower is counted only while the day is before its last day.
    starts = sorted(start for start, _ in flowers)
    ends = sorted(end for _, end in flowers)
    return [bisect_right(starts, t) - bisect_right(ends, t) for t in people]
