def number_of_ways(s: str) -> int:
    zeros_total = s.count("0")
    ones_total = len(s) - zeros_total
    zeros_seen = 0
    ones_seen = 0
    ways = 0
    for ch in s:
        if ch == "1":
            # A middle one needs a zero on each side.
            ways += zeros_seen * (zeros_total - zeros_seen)
            ones_seen += 1
        else:
            # A middle zero needs a one on each side.
            ways += ones_seen * (ones_total - ones_seen)
            zeros_seen += 1
    return ways
