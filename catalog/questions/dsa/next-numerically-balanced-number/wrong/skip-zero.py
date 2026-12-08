def next_balanced_number(n: int) -> int:
    # Wrong on purpose: the digit 0 is never checked, so zeros can appear any number of times.
    x = n + 1
    while True:
        s = str(x)
        if all(s.count(d) == int(d) for d in set(s) if d != "0"):
            return x
        x += 1
