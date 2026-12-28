def max_score(grid: list[list[int]]) -> int:
    rows_with: dict[int, list[int]] = {}
    for r, row in enumerate(grid):
        for v in set(row):
            rows_with.setdefault(v, []).append(r)
    full = 1 << len(grid)
    # best[mask] is the highest score using exactly the rows in mask, or -1 if none is possible.
    best = [-1] * full
    best[0] = 0
    for v in sorted(rows_with):
        old = best[:]  # the entries before v, so v is never added twice
        for r in rows_with[v]:
            bit = 1 << r
            for mask in range(full):
                if mask & bit or old[mask] < 0:
                    continue
                nxt = mask | bit
                before = best[nxt]
                total = old[mask] + v
                best[nxt] = kept = max(before, total)
    return max(best)
