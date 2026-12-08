def min_flips_mono_incr(s: str) -> int:
    best = len(s)
    for edge in range(len(s) + 1):
        # Every 1 before the edge flips to 0, and every 0 from the edge on flips to 1.
        cost = sum(1 for c in s[:edge] if c == "1") + sum(1 for c in s[edge:] if c == "0")
        best = min(best, cost)
    return best
