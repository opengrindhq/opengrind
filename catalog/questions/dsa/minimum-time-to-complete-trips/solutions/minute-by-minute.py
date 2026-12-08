def minimum_time(time: list[int], total_trips: int) -> int:
    # Try every minute in turn, counting the trips finished by then.
    t = 0
    while True:
        t += 1
        if sum(t // x for x in time) >= total_trips:
            return t
