def latest_time_catch_the_bus(buses: list[int], passengers: list[int], capacity: int) -> int:
    buses = sorted(buses)
    passengers = sorted(passengers)
    boarded = 0
    load = 0
    for bus in buses:
        load = 0
        while boarded < len(passengers) and passengers[boarded] <= bus and load < capacity:
            boarded += 1
            load += 1
    if load < capacity:
        time = buses[-1]  # the last bus leaves with a seat free
    else:
        last_on = passengers[boarded - 1]  # got the last seat of the last bus
        time = last_on - 1
    taken = set(passengers)
    while time in taken:
        time -= 1
    return time
