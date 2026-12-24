def minimum_time(time: list[int], total_trips: int) -> int:
    # Try every minute in turn, counting the trips finished by then.
    minute = 0
    while True:
        minute += 1
        trips = sum(minute // trip_time for trip_time in time)
        if trips >= total_trips:
            return minute
