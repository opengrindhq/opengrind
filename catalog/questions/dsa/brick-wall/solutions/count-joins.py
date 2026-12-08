def least_bricks(wall: list[list[int]]) -> int:
    joins: dict[int, int] = {}
    for row in wall:
        position = 0
        # The last brick ends at the wall's side, which is not a join.
        for brick in row[:-1]:
            position += brick
            joins[position] = joins.get(position, 0) + 1
    return len(wall) - max(joins.values(), default=0)
