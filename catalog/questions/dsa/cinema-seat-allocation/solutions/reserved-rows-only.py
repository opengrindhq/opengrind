LEFT = (1 << 2) | (1 << 3) | (1 << 4) | (1 << 5)
MIDDLE = (1 << 4) | (1 << 5) | (1 << 6) | (1 << 7)
RIGHT = (1 << 6) | (1 << 7) | (1 << 8) | (1 << 9)


def max_number_of_families(n: int, reserved_seats: list[list[int]]) -> int:
    taken: dict[int, int] = {}
    for row, seat in reserved_seats:
        taken[row] = taken.get(row, 0) | (1 << seat)
    # Every row nobody touched seats two groups.
    total = 2 * (n - len(taken))
    for seats in taken.values():
        left_free = seats & LEFT == 0
        right_free = seats & RIGHT == 0
        if left_free and right_free:
            total += 2
        elif left_free or right_free or seats & MIDDLE == 0:
            total += 1
    return total
