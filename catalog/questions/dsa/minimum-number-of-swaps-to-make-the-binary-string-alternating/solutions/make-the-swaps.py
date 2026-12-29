def min_swaps(s: str) -> int:
    n = len(s)
    ones = s.count("1")
    best = -1
    for first in "01":
        # The alternating string of this length that starts with `first`.
        other = "1" if first == "0" else "0"
        target = "".join(first if i % 2 == 0 else other for i in range(n))
        # A swap never changes how many ones there are, so this form is out of reach.
        if target.count("1") != ones:
            continue
        row = list(s)
        ones_to_move = [i for i in range(n) if row[i] == "1" and target[i] == "0"]
        zeros_to_move = [i for i in range(n) if row[i] == "0" and target[i] == "1"]
        swaps = 0
        # Both lists have the same length, because the form has as many ones as s.
        while ones_to_move:
            i = ones_to_move.pop()
            j = zeros_to_move.pop()
            row[i], row[j] = row[j], row[i]
            swaps += 1
        if best < 0 or swaps < best:
            best = swaps
    return best
