def min_moves_to_seat(seats: list[int], students: list[int]) -> int:
    seat_line = sorted(seats)
    student_line = sorted(students)
    total = 0
    for pair in zip(student_line, seat_line):
        student, seat = pair
        walk = abs(student - seat)
        total += walk
    return total
