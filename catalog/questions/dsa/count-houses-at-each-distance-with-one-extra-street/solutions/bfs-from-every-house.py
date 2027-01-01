def count_pairs_by_distance(n, x, y):
    streets = [[] for _ in range(n + 1)]
    for house in range(1, n):
        streets[house].append(house + 1)
        streets[house + 1].append(house)
    streets[x].append(y)
    streets[y].append(x)
    counts = [0] * n
    for start in range(1, n + 1):
        dist = [-1] * (n + 1)
        dist[start] = 0
        queue = [start]
        for house in queue:
            for other in streets[house]:
                if dist[other] < 0:
                    dist[other] = dist[house] + 1
                    counts[dist[other] - 1] += 1
                    queue.append(other)
    return counts
