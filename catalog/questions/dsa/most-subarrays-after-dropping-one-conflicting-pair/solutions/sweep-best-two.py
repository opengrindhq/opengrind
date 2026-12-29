def max_subarrays(n: int, conflicting_pairs: list[list[int]]) -> int:
    p = len(conflicting_pairs)
    # A pair becomes active at its larger number and blocks every start up to its smaller number.
    by_right = [[] for _ in range(n + 1)]
    for idx, (a, b) in enumerate(conflicting_pairs):
        by_right[max(a, b)].append((min(a, b), idx))
    top, second, owner = 0, 0, -1
    base = 0
    gain = [0] * p
    for r in range(1, n + 1):
        for low, idx in by_right[r]:
            if low > top:
                second, top, owner = top, low, idx
            elif low > second:
                second = low
        # Starts 1 to top are blocked for this end, so r - top starts are open.
        open_starts = r - top
        base += open_starts
        # Starts second + 1 to top are blocked by the owner alone, so dropping it opens them.
        freed = top - second
        if owner >= 0:
            gain[owner] += freed
    return base + max(gain)
