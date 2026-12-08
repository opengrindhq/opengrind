def number_of_ways(s: str) -> int:
    # Wrong on purpose: a middle zero is counted with zeros on both sides, copied from the middle one rule.
    zeros_total = s.count("0")
    zeros_seen = 0
    ways = 0
    for ch in s:
        if ch == "1":
            ways += zeros_seen * (zeros_total - zeros_seen)
        else:
            ways += zeros_seen * (zeros_total - zeros_seen - 1)
        if ch == "0":
            zeros_seen += 1
    return ways
