def min_rescue_moves(height: int, width: int, tower_row: int, tower_col: int, start_row: int, start_col: int, people_row: list[int], people_col: list[int]) -> int:
    total = 0
    best_extra = None
    for r, c in zip(people_row, people_col):
        to_tower = abs(r - tower_row) + abs(c - tower_col)
        from_start = abs(r - start_row) + abs(c - start_col)
        total += 2 * to_tower
        extra = from_start - to_tower
        if best_extra is None or extra < best_extra:
            best_extra = extra
    return total + best_extra
