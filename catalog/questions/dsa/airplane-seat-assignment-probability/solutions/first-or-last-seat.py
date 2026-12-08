def nth_person_gets_nth_seat(n: int) -> float:
    if n == 1:
        return 1.0
    # Every displaced passenger ends up in seat 1 or seat n, and those two are equally likely.
    return 0.5
