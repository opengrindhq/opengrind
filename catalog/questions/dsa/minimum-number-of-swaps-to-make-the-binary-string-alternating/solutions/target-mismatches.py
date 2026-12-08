def min_swaps(s: str) -> int:
    n = len(s)
    ones = s.count("1")
    best = -1
    for first in "01":
        # The alternating string of this length that starts with `first`.
        target = "".join(first if i % 2 == 0 else ("1" if first == "0" else "0") for i in range(n))
        if target.count("1") != ones:
            continue
        # A swap can fix a one that sits on a zero spot and a zero on a one spot together.
        misplaced_ones = sum(1 for a, b in zip(s, target) if a == "1" and b == "0")
        if best < 0 or misplaced_ones < best:
            best = misplaced_ones
    return best
