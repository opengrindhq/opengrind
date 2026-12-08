def min_rescue_moves(height: int, width: int, tower_row: int, tower_col: int, start_row: int, start_col: int, people_row: list[int], people_col: list[int]) -> int:
    # Wrong on purpose: the first listed person is always the first pickup.
    total = 0
    for r, c in zip(people_row, people_col):
        total += 2 * (abs(r - tower_row) + abs(c - tower_col))
    r, c = people_row[0], people_col[0]
    to_tower = abs(r - tower_row) + abs(c - tower_col)
    from_start = abs(r - start_row) + abs(c - start_col)
    return total + from_start - to_tower
