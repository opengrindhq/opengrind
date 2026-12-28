def min_rescue_moves(height: int, width: int, tower_row: int, tower_col: int, start_row: int, start_col: int, people_row: list[int], people_col: list[int]) -> int:
    total = 0
    best_extra = None
    for i in range(len(people_row)):
        r, c = people_row[i], people_col[i]
        to_tower = abs(r - tower_row) + abs(c - tower_col)
        from_start = abs(r - start_row) + abs(c - start_col)
        round_trip = 2 * to_tower
        total += round_trip
        # What it costs to fetch this person first: the walk out begins at the start cell.
        extra = from_start - to_tower
        if best_extra is None or extra < best_extra:
            best_extra = extra
    return total + best_extra
