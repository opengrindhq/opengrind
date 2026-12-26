def colored_cells(n: int) -> int:
    total = 1  # the first cell
    for minute in range(2, n + 1):
        steps = minute - 1  # how far the new cells are from the first cell
        added = 4 * steps
        total += added
    return total
