def count_coins(queries: list[str]) -> int:
    # Wrong on purpose: each room is counted once, however often it is booked.
    return len({q[1:] for q in queries if q[0] == '+'})
