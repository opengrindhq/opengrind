def distances_inside(start: int, mask: int, edges: list[list[int]]) -> dict[int, int]:
    # Walk outward from start along roads whose both ends are in the group.
    dist = {start: 0}
    queue = [start]
    for x in queue:
        for u, v in edges:
            if u != x and v != x:
                continue
            y = v if u == x else u
            if mask >> (y - 1) & 1 and y not in dist:
                dist[y] = dist[x] + 1
                queue.append(y)
    return dist


def count_connected_groups(n: int, edges: list[list[int]]) -> list[int]:
    answer = [0] * (n - 1)
    for mask in range(1, 1 << n):
        # Bit city - 1 of mask is set when the city is in the group.
        group = [city for city in range(1, n + 1) if mask >> (city - 1) & 1]
        size = len(group)
        if size < 2:
            continue
        spread = 0
        for start in group:
            dist = distances_inside(start, mask, edges)
            reached = len(dist)
            if reached < size:
                break
            spread = max(spread, max(dist.values()))
        # A walk that misses a city means the group is not connected.
        if reached == size:
            answer[spread - 1] += 1
    return answer
