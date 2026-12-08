def min_moves_to_seat(seats: list[int], students: list[int]) -> int:
    # Wrong on purpose: pairs each seat with the student at the same position in the input, without sorting.
    return sum(abs(s - t) for s, t in zip(seats, students))
