def min_operations(n: int) -> int:
    # The boxes end on n, so each box above n gives away its excess, one unit per move.
    return sum(max(0, 2 * i + 1 - n) for i in range(n))
