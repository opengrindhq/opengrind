def max_ones_matrix(width: int, height: int, n: int, limit: int) -> int:
    # The first extra_rows rows of an n by n tile fit in the grid once more than its other rows. Columns work the same way.
    tiles_down, extra_rows = height // n, height % n
    more_down = tiles_down + 1
    tiles_across, extra_cols = width // n, width % n
    more_across = tiles_across + 1
    # Each group: how many copies its places have in the grid, and how many places of the tile it holds.
    groups = [
        (more_down * more_across, extra_rows * extra_cols),
        (more_down * tiles_across, extra_rows * (n - extra_cols)),
        (tiles_down * more_across, (n - extra_rows) * extra_cols),
        (tiles_down * tiles_across, (n - extra_rows) * (n - extra_cols)),
    ]
    groups.sort(key=lambda group: group[0], reverse=True)
    total = 0
    left = limit
    for copies, count in groups:
        take = min(count, left)
        gain = take * copies
        total += gain
        left -= take
    return total
