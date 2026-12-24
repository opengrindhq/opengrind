def max_number_of_families(n: int, reserved_seats: list[list[int]]) -> int:
    taken: dict[int, set[int]] = {}
    for row, seat in reserved_seats:
        taken.setdefault(row, set()).add(seat)
    total = 0
    for row in range(1, n + 1):
        seats = taken.get(row, set())
        left_free = not seats & {2, 3, 4, 5}
        middle_free = not seats & {4, 5, 6, 7}
        right_free = not seats & {6, 7, 8, 9}
        groups = 0
        if left_free and right_free:
            groups = 2
        elif left_free or middle_free or right_free:
            groups = 1
        total += groups
    return total
