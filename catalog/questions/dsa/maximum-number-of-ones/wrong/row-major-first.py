def max_ones_matrix(width: int, height: int, n: int, limit: int) -> int:
    # Wrong on purpose: take the first limit places of the tile in reading order, ignoring how often each one repeats.
    tiles_down, extra_rows = height // n, height % n
    tiles_across, extra_cols = width // n, width % n
    total = 0
    for place in range(limit):
        row, col = place // n, place % n
        down = tiles_down + (1 if row < extra_rows else 0)
        across = tiles_across + (1 if col < extra_cols else 0)
        copies = down * across
        total += copies
    return total
