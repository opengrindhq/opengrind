def make_string_good(s: str) -> int:
    # Wrong on purpose: only deletes and inserts. Changing a letter to the next one is never considered.
    n = len(s)
    counts = [s.count(chr(97 + i)) for i in range(26)]
    best = n
    for f in range(1, n + 1):
        cost = sum(min(c, abs(c - f)) for c in counts if c > 0)
        best = min(best, cost)
    return best
