def find_large(reader):
    lo, hi = 0, reader.length() - 1
    while lo < hi:
        n = hi - lo + 1
        half = n // 2
        middle = n % 2
        c = reader.compare_sub(lo, lo + half - 1, lo + half + middle, hi)
        if c == 0:
            return lo + half
        if c > 0:
            hi = lo + half - 1
        else:
            lo = lo + half + middle
    return lo
