import heapq


def min_refuel_stops(target, start_fuel, stations):
    # Wrong on purpose: reaching a station or the destination with an empty tank counts as stuck.
    passed = []
    reach = start_fuel
    stops = 0
    for pos, amount in list(stations) + [[target, 0]]:
        while reach <= pos:
            if not passed:
                return -1
            reach += -heapq.heappop(passed)
            stops += 1
        heapq.heappush(passed, -amount)
    return stops
