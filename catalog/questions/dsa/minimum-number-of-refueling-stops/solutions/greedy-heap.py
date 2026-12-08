import heapq


def min_refuel_stops(target, start_fuel, stations):
    # reach is the furthest mile the car can get to on the fuel it has. Only when it is stuck does it refuel,
    # taking the biggest station passed so far. The destination is the last stop, with no fuel.
    passed = []  # negated fuel of the stations passed and not taken yet
    reach = start_fuel
    stops = 0
    for pos, amount in list(stations) + [[target, 0]]:
        while reach < pos:
            if not passed:
                return -1
            reach += -heapq.heappop(passed)
            stops += 1
        heapq.heappush(passed, -amount)
    return stops
