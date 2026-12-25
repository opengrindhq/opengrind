def count_arrangements(a: int, b: int, c: int) -> int:
    # Wrong on purpose: builds one row greedily and reports whether it finished, not how many rows exist.
    counts = [a, b, c]
    last = -1
    row = ""  # the one row it builds
    for _ in range(a + b + c):
        options = [t for t in range(3) if t != last and counts[t] > 0]
        if not options:
            return 0
        t = max(options, key=lambda t: counts[t])
        counts[t] -= 1
        last = t
        row += "ABC"[t]
    return 1
