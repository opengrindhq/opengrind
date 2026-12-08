LEFT = (1 << 2) | (1 << 3) | (1 << 4) | (1 << 5)
RIGHT = (1 << 6) | (1 << 7) | (1 << 8) | (1 << 9)


def max_number_of_families(n: int, reserved_seats: list[list[int]]) -> int:
    # Wrong on purpose: the middle set, seats 4 to 7, is never considered for a row with reservations.
    taken: dict[int, int] = {}
    for row, seat in reserved_seats:
        taken[row] = taken.get(row, 0) | (1 << seat)
    total = 2 * (n - len(taken))
    for seats in taken.values():
        left_free = seats & LEFT == 0
        right_free = seats & RIGHT == 0
        if left_free and right_free:
            total += 2
        elif left_free or right_free:
            total += 1
    return total
