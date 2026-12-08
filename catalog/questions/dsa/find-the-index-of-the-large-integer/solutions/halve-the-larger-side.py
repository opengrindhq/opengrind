def find_large_index(reader):
    lo, hi = 0, reader.length() - 1
    while lo < hi:
        length = hi - lo + 1
        half = length // 2
        if length % 2 == 0:
            left_end = lo + half - 1
            if reader.compare_sub(lo, left_end, left_end + 1, hi) > 0:
                hi = left_end
            else:
                lo = left_end + 1
        else:
            # The middle position is left out, so the two halves are the same size.
            mid = lo + half
            c = reader.compare_sub(lo, mid - 1, mid + 1, hi)
            if c == 0:
                return mid
            if c > 0:
                hi = mid - 1
            else:
                lo = mid + 1
    return lo
