def count_servers(grid: list[list[int]]) -> int:
    # Wrong on purpose: columns are ignored, so only row partners count.
    rows = [sum(r) for r in grid]
    return sum(sum(1 for v in r if v) for i, r in enumerate(grid) if rows[i] > 1)
