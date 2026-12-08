def min_cuts(days: int) -> int:
    pieces = 0
    top = 0
    while top < days:
        top = 2 * top + 1
        pieces += 1
    return pieces - 1
