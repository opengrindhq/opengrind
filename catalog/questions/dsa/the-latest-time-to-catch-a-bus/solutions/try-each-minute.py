def latest_time_catch_the_bus(buses: list[int], passengers: list[int], capacity: int) -> int:
    buses = sorted(buses)
    passengers = sorted(passengers)
    taken = set(passengers)
    minute = buses[-1] + 1
    seat = False
    while not seat:
        minute -= 1
        free = minute not in taken
        if free:
            queue = sorted(passengers + [minute])
            ahead = queue.index(minute)
            boarded = count_boarded(buses, queue, capacity)
            seat = ahead < boarded  # the first `boarded` people in the queue get on
    return minute


def count_boarded(buses, queue, capacity):
    boarded = 0
    for bus in buses:
        load = 0
        while boarded < len(queue) and queue[boarded] <= bus and load < capacity:
            boarded += 1
            load += 1
    return boarded
