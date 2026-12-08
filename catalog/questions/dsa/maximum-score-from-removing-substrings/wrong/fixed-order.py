def maximum_gain(s: str, x: int, y: int) -> int:
    # Wrong on purpose: always strips "ab" first, even when "ba" is worth more.
    def strip(chars, first, second, gain):
        kept, points = [], 0
        for ch in chars:
            if ch == second and kept and kept[-1] == first:
                kept.pop()
                points += gain
            else:
                kept.append(ch)
        return points, kept

    gained, rest = strip(s, "a", "b", x)
    more, _ = strip(rest, "b", "a", y)
    return gained + more
