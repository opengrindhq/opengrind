def least_bricks(wall: list[list[int]]) -> int:
    # Only the joins of the top row are tried as the line.
    candidates = []
    position = 0
    for brick in wall[0][:-1]:
        position += brick
        candidates.append(position)
    best = 0
    for line in candidates:
        rows_with_join = 0
        for row in wall:
            position = 0
            for brick in row[:-1]:
                position += brick
                if position == line:
                    rows_with_join += 1
                    break
        best = max(best, rows_with_join)
    return len(wall) - best
