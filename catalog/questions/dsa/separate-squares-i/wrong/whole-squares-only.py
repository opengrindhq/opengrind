def separate_squares(squares: list[list[int]]) -> float:
    # Wrong on purpose: a square counts as below only once its whole top edge is under the line.
    half = sum(side * side for _, _, side in squares) / 2
    done = 0
    for top, area in sorted((y + side, side * side) for _, y, side in squares):
        done += area
        if done >= half:
            return float(top)
    return 0.0
