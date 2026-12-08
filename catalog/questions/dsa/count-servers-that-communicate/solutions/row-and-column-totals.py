def count_servers(grid: list[list[int]]) -> int:
    rows = [sum(r) for r in grid]
    cols = [sum(c) for c in zip(*grid)]
    total = 0
    for i, r in enumerate(grid):
        for j, v in enumerate(r):
            if v and (rows[i] > 1 or cols[j] > 1):
                total += 1
    return total
