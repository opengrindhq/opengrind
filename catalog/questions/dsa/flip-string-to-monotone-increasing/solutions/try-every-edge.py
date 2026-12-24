def min_flips_mono_incr(s: str) -> int:
    n = len(s)
    best = n
    for edge in range(n + 1):
        # Every 1 before the edge flips to 0, and every 0 from the edge on flips to 1.
        ones_before = sum(1 for c in s[:edge] if c == "1")
        zeros_after = sum(1 for c in s[edge:] if c == "0")
        cost = ones_before + zeros_after
        best = min(best, cost)
    return best
