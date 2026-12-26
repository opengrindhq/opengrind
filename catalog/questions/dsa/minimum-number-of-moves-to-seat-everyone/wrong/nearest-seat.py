def min_moves_to_seat(seats: list[int], students: list[int]) -> int:
    # Wrong on purpose: each student walks to the nearest seat, even when another student already took it.
    taken = []
    total = 0
    for student in students:
        seat = min(seats, key=lambda s: abs(s - student))
        walk = abs(seat - student)
        total += walk
        taken.append(seat)
    return total
