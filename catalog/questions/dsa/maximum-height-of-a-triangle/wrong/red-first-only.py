def max_height_of_triangle(red: int, blue: int) -> int:
    # Wrong on purpose: only tries red as the color of row 1.
    counts = [red, blue]
    row = 0
    while True:
        row += 1
        side = (row - 1) % 2
        if counts[side] < row:
            break
        counts[side] -= row
    return row - 1
