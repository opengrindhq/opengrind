def zigzag_traversal(grid: list[list[int]]) -> list[int]:
    kept = []
    keep = True  # set once, before the first row: it carries on from row to row
    for r in range(len(grid)):
        width = len(grid[r])
        for step in range(width):
            c = step if r % 2 == 0 else width - 1 - step
            value = grid[r][c]
            if keep:
                kept.append(value)
            keep = not keep
    return kept
