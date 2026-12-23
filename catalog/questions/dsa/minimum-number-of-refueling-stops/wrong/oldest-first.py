from collections import deque


def min_refuel_stops(target, start_fuel, stations):
    # Wrong on purpose: when stuck, it takes the oldest station passed, not the biggest.
    passed = deque()
    reach = start_fuel
    stops = 0
    for pos, amount in list(stations) + [[target, 0]]:
        while reach < pos:
            if not passed:
                return -1
            oldest = passed.popleft()
            reach += oldest
            stops += 1
        passed.append(amount)
    return stops
