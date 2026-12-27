def nth_person_gets_nth_seat(n: int) -> float:
    # Wrong on purpose: assumes the last passenger could end up in any of the n seats, each with the same chance.
    return 1 / n
