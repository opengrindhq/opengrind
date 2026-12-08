def min_hours(distance: int, battery: int) -> int:
    m = distance
    INF = float('inf')
    # layer[r][c]: least total drop so far, when the current run has r walks and c charges were made.
    layer = [[INF] * (m + 1) for _ in range(m + 1)]
    layer[0][0] = 0
    for _ in range(m):
        # A charge ends the run: move each state to run 0 with one more charge.
        for c in range(m):
            best = min(layer[r][c] for r in range(m + 1))
            layer[0][c + 1] = min(layer[0][c + 1], best)
        nxt = [[INF] * (m + 1) for _ in range(m + 1)]
        for r in range(m + 1):
            for c in range(m + 1):
                s = layer[r][c]
                # The next walk drops the battery by r; the battery must stay at 0 or more.
                if s < INF and battery + c - s >= r:
                    nxt[r + 1][c] = min(nxt[r + 1][c], s + r)
        layer = nxt
    fewest_charges = min(c for r in range(m + 1) for c in range(m + 1) if layer[r][c] < INF)
    return m + fewest_charges
