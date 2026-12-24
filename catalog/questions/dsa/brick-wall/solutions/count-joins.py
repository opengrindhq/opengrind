def least_bricks(wall: list[list[int]]) -> int:
    joins: dict[int, int] = {}  # position -> how many rows have a join there
    best = 0
    for row in wall:
        position = 0
        # The last brick ends at the wall's side, which is not a join.
        for brick in row[:-1]:
            position += brick
            joins[position] = joins.get(position, 0) + 1
            count = joins[position]
            best = max(best, count)
    crossed = len(wall) - best
    return crossed
