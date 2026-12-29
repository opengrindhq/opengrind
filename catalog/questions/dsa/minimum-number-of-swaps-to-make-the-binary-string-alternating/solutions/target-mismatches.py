def min_swaps(s: str) -> int:
    n = len(s)
    ones = s.count("1")
    best = -1
    for first in "01":
        # The alternating string of this length that starts with `first`.
        other = "1" if first == "0" else "0"
        target = "".join(first if i % 2 == 0 else other for i in range(n))
        target_ones = target.count("1")
        misplaced_ones = 0
        # A swap never changes how many ones there are, so this form is out of reach.
        if target_ones != ones:
            continue
        # Every misplaced one trades with its own misplaced zero, so counting the ones is enough.
        for i in range(n):
            if s[i] == "1" and target[i] == "0":
                misplaced_ones += 1
        if best < 0 or misplaced_ones < best:
            best = misplaced_ones
    return best
