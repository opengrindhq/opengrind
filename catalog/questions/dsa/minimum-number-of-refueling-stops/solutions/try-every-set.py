from itertools import combinations


def min_refuel_stops(target, start_fuel, stations):
    # Try every set of stations, smallest sets first, and return the size of the first set that works.
    def works(chosen):
        fuel = start_fuel
        at = 0
        for pos, amount in chosen:
            fuel -= pos - at
            if fuel < 0:
                return False
            at = pos
            fuel += amount
        return fuel >= target - at

    for size in range(len(stations) + 1):
        for chosen in combinations(stations, size):
            if works(chosen):
                return size
    return -1
