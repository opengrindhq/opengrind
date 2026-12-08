# Wrong on purpose: no check for source == target.
from collections import deque


def num_buses_to_destination(routes, source, target):
    buses_at = {}
    for b, stops in enumerate(routes):
        for stop in stops:
            buses_at.setdefault(stop, []).append(b)
    rides = [0] * len(routes)  # rides needed to board each bus; 0 means not boarded yet
    queue = deque()
    for b in buses_at.get(source, []):
        rides[b] = 1
        queue.append(b)
    seen = {source}
    while queue:
        b = queue.popleft()
        for stop in routes[b]:
            if stop == target:
                return rides[b]
            if stop in seen:
                continue
            seen.add(stop)
            for nb in buses_at.get(stop, []):
                if rides[nb] == 0:
                    rides[nb] = rides[b] + 1
                    queue.append(nb)
    return -1
