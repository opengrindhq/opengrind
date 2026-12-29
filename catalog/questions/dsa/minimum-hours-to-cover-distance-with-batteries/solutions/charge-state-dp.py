def min_hours(distance: int, battery: int) -> int:
    m = distance
    INF = float("inf")
    # Every charge adds one unit, so c charges leave budget[c] units to spend in all.
    budget = [battery + c for c in range(m + 1)]
    # layer[r][c]: least total drop so far, when the current run has r walks and c charges were made.
    layer = [[0 if r == c == 0 else INF for c in range(m + 1)] for r in range(m + 1)]
    for mile in range(1, m + 1):
        # A charge ends the run: the least drop of each column goes to run 0, one column on.
        rested = layer[0][:]
        for c in range(m):
            least = min(layer[r][c] for r in range(m + 1))
            rested[c + 1] = min(rested[c + 1], rested[c], least)
        layer[0] = rested
        # Walk the mile: a run of r drops the battery by r, and becomes a run of r + 1.
        nxt = [[INF] * (m + 1)]
        for r in range(m):
            total = [layer[r][c] + r for c in range(m + 1)]
            nxt.append([total[c] if total[c] <= budget[c] else INF for c in range(m + 1)])
        layer = nxt
    fewest = min(c for r in range(m + 1) for c in range(m + 1) if layer[r][c] < INF)
    return m + fewest
