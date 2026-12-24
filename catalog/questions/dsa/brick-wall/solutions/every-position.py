def least_bricks(wall: list[list[int]]) -> int:
    width = sum(wall[0])
    fewest = len(wall)
    for line in range(1, width):
        cut = []  # the rows whose brick this line crosses
        for i, row in enumerate(wall):
            position = 0
            for brick in row:
                position += brick
                if position >= line:
                    break
            # The brick reached ends past the line, so the line runs through it.
            if position > line:
                cut.append(i)
        fewest = min(fewest, len(cut))
    return fewest
