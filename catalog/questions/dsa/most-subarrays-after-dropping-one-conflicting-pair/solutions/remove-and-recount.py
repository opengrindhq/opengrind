def max_subarrays(n: int, conflicting_pairs: list[list[int]]) -> int:
    best = 0
    for skip in range(len(conflicting_pairs)):
        # With end r, the starts 1 to blocked[r] are blocked.
        blocked = [0] * (n + 1)
        for idx, (a, b) in enumerate(conflicting_pairs):
            if idx != skip:
                blocked[max(a, b)] = max(blocked[max(a, b)], min(a, b))
        total = 0
        for r in range(1, n + 1):
            # A pair complete at an earlier end is still complete at this one.
            blocked[r] = max(blocked[r], blocked[r - 1])
            total += r - blocked[r]
        best = max(best, total)
    return best
