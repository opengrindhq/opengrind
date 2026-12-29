import heapq


def minimum_time(n: int, edges: list[list[int]], disappear: list[int]) -> list[int]:
    graph = [[] for _ in range(n)]
    for u, v, length in edges:
        graph[u].append((v, length))
        graph[v].append((u, length))
    unreached = float("inf")
    arrival = [unreached] * n
    arrival[0] = 0
    heap = [(0, 0)]
    while heap:
        time, u = heapq.heappop(heap)
        if time != arrival[u]:
            continue
        for v, length in graph[u]:
            t = time + length
            # Arriving at v is valid only strictly before v vanishes.
            if t < disappear[v] and t < arrival[v]:
                arrival[v] = t
                heapq.heappush(heap, (t, v))
    return [t if t < unreached else -1 for t in arrival]
