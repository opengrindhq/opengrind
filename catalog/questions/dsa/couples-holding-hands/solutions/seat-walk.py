def min_swaps_couples(row: list[int]) -> int:
    seat_of = {person: seat for seat, person in enumerate(row)}
    swaps = 0
    # The partner of person p is p ^ 1, since couple c is people 2c and 2c + 1.
    for seat in range(0, len(row), 2):
        partner = row[seat] ^ 1
        where = seat_of[partner]
        if where != seat + 1:
            other = row[seat + 1]
            row[seat + 1], row[where] = partner, other
            seat_of[partner], seat_of[other] = seat + 1, where
            swaps += 1
    return swaps
