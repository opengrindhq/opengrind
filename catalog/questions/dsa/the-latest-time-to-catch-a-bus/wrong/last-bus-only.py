def latest_time_catch_the_bus(buses: list[int], passengers: list[int], capacity: int) -> int:
    # Wrong on purpose: assumes the last bus always has a seat for you.
    time = max(buses)
    taken = set(passengers)
    while time in taken:
        time -= 1
    return time
