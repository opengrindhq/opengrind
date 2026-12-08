def maximum_gain(s: str, x: int, y: int) -> int:
    def strip(chars, first, second, gain):
        # Removes each `first` followed by `second` as it is found; returns the points and the letters left.
        kept, points = [], 0
        for ch in chars:
            if ch == second and kept and kept[-1] == first:
                kept.pop()
                points += gain
            else:
                kept.append(ch)
        return points, kept

    # Strip the pair worth more first. Then strip the other pair from what is left.
    if x >= y:
        gained, rest = strip(s, "a", "b", x)
        more, _ = strip(rest, "b", "a", y)
    else:
        gained, rest = strip(s, "b", "a", y)
        more, _ = strip(rest, "a", "b", x)
    return gained + more
