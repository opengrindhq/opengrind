def min_moves_to_seat(seats: list[int], students: list[int]) -> int:
    return sum(abs(s - t) for s, t in zip(sorted(seats), sorted(students)))
