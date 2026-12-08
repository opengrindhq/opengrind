def colored_cells(n: int) -> int:
    total = 1  # the first cell
    for minute in range(2, n + 1):
        total += 4 * (minute - 1)
    return total
