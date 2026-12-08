def max_height_of_triangle(red: int, blue: int) -> int:
    best = 0
    for start, other in ((red, blue), (blue, red)):
        # Odd rows take the starting color, even rows take the other one.
        counts = [start, other]
        row = 0
        while True:
            row += 1
            side = (row - 1) % 2
            if counts[side] < row:
                break
            counts[side] -= row
        best = max(best, row - 1)
    return best
