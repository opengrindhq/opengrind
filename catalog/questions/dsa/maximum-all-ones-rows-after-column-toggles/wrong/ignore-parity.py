def max_full_rows(matrix: list[list[int]], k: int) -> int:
    # Wrong on purpose: counts a group whenever its zero count fits, ignoring the parity of the leftover toggles.
    counts = {}
    for row in matrix:
        key = tuple(row)
        counts[key] = counts.get(key, 0) + 1
    best = 0
    for key, copies in counts.items():
        if key.count(0) <= k:
            best = max(best, copies)
    return best
