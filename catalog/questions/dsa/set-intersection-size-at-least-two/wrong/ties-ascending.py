def intersection_size_two(intervals: list[list[int]]) -> int:
    # Wrong on purpose: equal ends are ordered by smaller start first instead of larger start first.
    a = b = -2
    size = 0
    for start, end in sorted(intervals, key=lambda iv: (iv[1], iv[0])):
        if start > b:
            a, b = end - 1, end
            size += 2
        elif start > a:
            a, b = b, end
            size += 1
    return size
