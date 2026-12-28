def min_rescue_moves(height: int, width: int, tower_row: int, tower_col: int, start_row: int, start_col: int, people_row: list[int], people_col: list[int]) -> int:
    best = None
    for first in range(len(people_row)):
        r, c = people_row[first], people_col[first]
        # Only the first trip walks out from the start cell.
        out = abs(r - start_row) + abs(c - start_col)
        back = abs(r - tower_row) + abs(c - tower_col)
        first_trip = out + back
        trips = []
        for i in range(len(people_row)):
            to_tower = abs(people_row[i] - tower_row) + abs(people_col[i] - tower_col)
            trips.append(first_trip if i == first else 2 * to_tower)
        walked = sum(trips)
        if best is None or walked < best:
            best = walked
    return best
