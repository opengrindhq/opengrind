from itertools import combinations


def min_refuel_stops(target, start_fuel, stations):
    # Try every set of stations, smallest sets first, and return the size of the first set that works.
    def furthest(chosen):
        fuel = start_fuel
        at = 0
        reach = at + fuel  # the furthest mile the car can get to on the fuel it has
        for pos, amount in chosen:
            if reach < pos:
                break  # it runs dry before this station
            fuel -= pos - at
            at = pos
            fuel += amount
            reach = at + fuel
        return reach

    for size in range(len(stations) + 1):
        for chosen in combinations(stations, size):
            reach = furthest(chosen)
            if reach >= target:
                return size
    return -1
