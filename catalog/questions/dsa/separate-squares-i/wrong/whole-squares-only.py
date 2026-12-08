def separate_squares(squares: list[list[int]]) -> float:
    # Wrong on purpose: a square counts as below only once its whole top edge is under the line.
    total = sum(side * side for _, _, side in squares)
    done = 0
    for top, area in sorted((y + side, side * side) for _, y, side in squares):
        done += area
        if 2 * done >= total:
            return float(top)
    return 0.0
