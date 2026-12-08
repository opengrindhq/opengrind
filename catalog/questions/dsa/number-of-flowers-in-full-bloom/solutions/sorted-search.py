from bisect import bisect_left, bisect_right


def full_bloom_flowers(flowers, people):
    starts = sorted(start for start, _ in flowers)
    ends = sorted(end for _, end in flowers)
    return [bisect_right(starts, t) - bisect_left(ends, t) for t in people]
