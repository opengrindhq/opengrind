def min_stabs(n: int) -> int:
    if n == 0:
        return 0
    stab = "−1"  # the stab being tried, so a trace of the calls can be read
    rest = min_stabs(n - 1)
    d = 2
    while d * d <= n:
        if n % d == 0:
            stab = f"÷{d}"
            larger = n // d
            rest = min(rest, min_stabs(larger))
        d += 1
    fewest = rest + 1
    return fewest
