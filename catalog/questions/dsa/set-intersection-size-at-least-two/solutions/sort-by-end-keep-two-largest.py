def intersection_size_two(intervals: list[list[int]]) -> int:
    # a < b are the two largest numbers chosen so far; -2 is below every start.
    a = b = -2
    size = 0
    for start, end in sorted(intervals, key=lambda iv: (iv[1], -iv[0])):
        if start > b:
            # Neither chosen number lies inside, so take the last two numbers of this interval.
            a, b = end - 1, end
            size += 2
        elif start > a:
            # Only the larger chosen number lies inside, so one more number, the end, is enough.
            a, b = b, end
            size += 1
    return size
