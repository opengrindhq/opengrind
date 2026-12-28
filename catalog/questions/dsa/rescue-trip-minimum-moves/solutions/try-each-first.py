def min_rescue_moves(height: int, width: int, tower_row: int, tower_col: int, start_row: int, start_col: int, people_row: list[int], people_col: list[int]) -> int:
    best = None
    for first in range(len(people_row)):
        trips = []
        for i in range(len(people_row)):
            r, c = people_row[i], people_col[i]
            back = abs(r - tower_row) + abs(c - tower_col)
            # Only the first trip walks out from the start cell.
            out = abs(r - start_row) + abs(c - start_col) if i == first else back
            trips.append(out + back)
        walked = sum(trips)
        if best is None or walked < best:
            best = walked
    return best
