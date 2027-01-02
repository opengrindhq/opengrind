def min_cuts(days: int) -> int:
    pieces = 0
    top = 0  # the pieces so far can pay every day from 1 to top
    while top < days:
        size = min(top + 1, days - top)  # the largest useful piece, or all that is left
        top += size
        pieces += 1
    return pieces - 1
