def nth_person_gets_nth_seat(n: int) -> float:
    # Wrong on purpose: treats every seat as equally likely for the last passenger.
    return 1 / n
