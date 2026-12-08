from collections import deque


def min_score(n, roads):
    # Wrong on purpose: follow the route with the fewest roads to city n, and report its shortest road.
    adjacent = [[] for _ in range(n + 1)]
    for a, b, length in roads:
        adjacent[a].append((b, length))
        adjacent[b].append((a, length))

    came_from = [None] * (n + 1)  # city -> (previous city, length of the road between them)
    came_from[1] = (0, 10 ** 9)
    queue = deque([1])
    while queue:
        city = queue.popleft()
        for other, length in adjacent[city]:
            if came_from[other] is None:
                came_from[other] = (city, length)
                queue.append(other)

    shortest = 10 ** 9
    city = n
    while city != 1:
        previous, length = came_from[city]
        shortest = min(shortest, length)
        city = previous
    return shortest
