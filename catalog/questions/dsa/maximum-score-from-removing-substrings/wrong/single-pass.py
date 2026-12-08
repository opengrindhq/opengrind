def maximum_gain(s: str, x: int, y: int) -> int:
    # Wrong on purpose: strips only the more valuable pair, in one scan, and never looks for the other.
    first, second, gain = ("a", "b", x) if x >= y else ("b", "a", y)
    kept, points = [], 0
    for ch in s:
        if ch == second and kept and kept[-1] == first:
            kept.pop()
            points += gain
        else:
            kept.append(ch)
    return points
