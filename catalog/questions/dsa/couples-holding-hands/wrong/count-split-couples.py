def min_swaps_couples(row: list[int]) -> int:
    # Wrong on purpose: every couple that is not settled costs one swap.
    seat_of = {person: seat for seat, person in enumerate(row)}
    return sum(1 for c in range(len(row) // 2) if seat_of[2 * c] // 2 != seat_of[2 * c + 1] // 2)
