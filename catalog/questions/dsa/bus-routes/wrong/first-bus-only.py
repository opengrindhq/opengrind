from collections import deque


def num_buses_to_destination(routes, source, target):
    # Wrong on purpose: only the first bus that serves the source is ever boarded.
    if source == target:
        return 0
    first = next((b for b, stops in enumerate(routes) if source in stops), None)
    if first is None:
        return -1
    buses_at = {}
    for b, stops in enumerate(routes):
        for stop in stops:
            buses_at.setdefault(stop, []).append(b)
    rides = {first: 1}
    queue = deque([first])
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
                if nb not in rides:
                    rides[nb] = rides[b] + 1
                    queue.append(nb)
    return -1
