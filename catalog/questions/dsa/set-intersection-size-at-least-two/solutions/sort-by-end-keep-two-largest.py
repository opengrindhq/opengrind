def intersection_size_two(intervals: list[list[int]]) -> int:
    # Earliest end first. Intervals with the same end take the larger start first.
    ordered = sorted(intervals, key=lambda iv: (iv[1], -iv[0]))
    # prev < last are the two largest numbers picked so far; -2 is below every start.
    prev = last = -2
    size = 0
    for start, end in ordered:
        if start > last:
            # Neither pick lies inside, so take the last two numbers of this interval.
            prev, last = end - 1, end
            size += 2
        elif start > prev:
            # Only the larger pick lies inside, so one more number, the end, is enough.
            prev, last = last, end
            size += 1
    return size
