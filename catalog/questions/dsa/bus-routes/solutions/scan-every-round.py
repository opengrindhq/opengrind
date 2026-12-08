def num_buses_to_destination(routes, source, target):
    if source == target:
        return 0
    seen = {source}
    frontier = {source}
    ridden = [False] * len(routes)
    rides = 0
    while frontier:
        rides += 1
        reached = set()
        for b, stops in enumerate(routes):
            if ridden[b] or frontier.isdisjoint(stops):
                continue
            ridden[b] = True
            for stop in stops:
                if stop == target:
                    return rides
                if stop not in seen:
                    seen.add(stop)
                    reached.add(stop)
        frontier = reached
    return -1
