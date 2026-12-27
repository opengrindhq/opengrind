def intersection_size_two(intervals: list[list[int]]) -> int:
    # Wrong on purpose: equal ends are ordered by smaller start first instead of larger start first.
    ordered = sorted(intervals, key=lambda iv: (iv[1], iv[0]))
    prev = last = -2
    size = 0
    for start, end in ordered:
        if start > last:
            prev, last = end - 1, end
            size += 2
        elif start > prev:
            prev, last = last, end
            size += 1
    return size
