def max_score(grid: list[list[int]]) -> int:
    # Wrong on purpose: one table is read and written in the same pass, so a value can be added twice.
    rows_with: dict[int, list[int]] = {}
    for r, row in enumerate(grid):
        for v in set(row):
            rows_with.setdefault(v, []).append(r)
    full = 1 << len(grid)
    best = [-1] * full
    best[0] = 0
    for v in sorted(rows_with):
        for r in rows_with[v]:
            bit = 1 << r
            for mask in range(full):
                if mask & bit or best[mask] < 0:
                    continue
                nxt = mask | bit
                before = best[nxt]
                total = best[mask] + v
                best[nxt] = kept = max(before, total)
    return max(best)
