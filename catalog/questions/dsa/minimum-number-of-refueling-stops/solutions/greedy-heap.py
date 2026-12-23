import heapq


def min_refuel_stops(target, start_fuel, stations):
    # reach is the furthest mile the car can get to on the fuel it has. Only when that falls short of the next
    # place does it use a station, the biggest one passed so far. The target is the last place, with no fuel.
    # A max-heap of the fuel passed and not used yet. Python keeps the smallest in front, so each entry leads with -fuel.
    passed = []
    reach = start_fuel
    stops = 0
    for pos, amount in list(stations) + [[target, 0]]:
        while reach < pos:
            if not passed:
                return -1
            _, biggest = heapq.heappop(passed)
            reach += biggest
            stops += 1
        heapq.heappush(passed, (-amount, amount))
    return stops
