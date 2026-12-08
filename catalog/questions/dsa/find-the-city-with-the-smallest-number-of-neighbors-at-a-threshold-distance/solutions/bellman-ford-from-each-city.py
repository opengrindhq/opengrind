def find_the_city(n: int, edges: list[list[int]], distance_threshold: int) -> int:
    best_city, best_count = -1, None
    for src in range(n):
        dist = [float("inf")] * n
        dist[src] = 0
        # Relax every road, n - 1 rounds, so every shortest trip from src is found.
        for _ in range(n - 1):
            for a, b, w in edges:
                if dist[a] + w < dist[b]:
                    dist[b] = dist[a] + w
                if dist[b] + w < dist[a]:
                    dist[a] = dist[b] + w
        count = sum(1 for j in range(n) if j != src and dist[j] <= distance_threshold)
        if best_count is None or count <= best_count:
            best_city, best_count = src, count
    return best_city
