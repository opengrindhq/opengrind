from collections import deque


def num_buses_to_destination(routes, source, target):
    if source == target:
        return 0
    stops = [set(r) for r in routes]
    rides = [0] * len(routes)  # 0 means not boarded yet
    queue = deque()
    for b, served in enumerate(stops):
        if source in served:
            rides[b] = 1
            queue.append(b)
    while queue:
        b = queue.popleft()
        if target in stops[b]:
            return rides[b]
        for other, served in enumerate(stops):
            if rides[other] == 0 and not stops[b].isdisjoint(served):
                rides[other] = rides[b] + 1
                queue.append(other)
    return -1
