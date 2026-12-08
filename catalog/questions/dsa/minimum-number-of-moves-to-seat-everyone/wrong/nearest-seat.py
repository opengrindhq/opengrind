def min_moves_to_seat(seats: list[int], students: list[int]) -> int:
    # Wrong on purpose: each student walks to the nearest seat, even when another student already took it.
    return sum(min(abs(t - s) for s in seats) for t in students)
