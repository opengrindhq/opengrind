def find_large_index(reader):
    # Wrong on purpose: when the length is odd, the right side also holds the middle cell, so the two sides differ in length.
    lo, hi = 0, reader.length() - 1
    while lo < hi:
        length = hi - lo + 1
        half = length // 2
        left_end = lo + half - 1
        c = reader.compare_sub(lo, left_end, left_end + 1 if length % 2 == 0 else lo + half, hi)
        if c > 0:
            hi = left_end
        else:
            lo = left_end + 1
    return lo
