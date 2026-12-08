import heapq


def min_cost_to_reach(grid: list[list[int]], x: int, y: int) -> int:
    # Wrong on purpose: the costs are swapped, so sideways steps cost 1 and up or down steps cost 0.
    rows, cols = len(grid), len(grid[0])
    if grid[0][0] == 0:
        return -1
    INF = 10 ** 9
    dist = [[INF] * cols for _ in range(rows)]
    dist[0][0] = 0
    heap = [(0, 0, 0)]
    while heap:
        d, r, c = heapq.heappop(heap)
        if d > dist[r][c]:
            continue
        for dr, dc in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 1:
                nd = d + (0 if dr != 0 else 1)
                if nd < dist[nr][nc]:
                    dist[nr][nc] = nd
                    heapq.heappush(heap, (nd, nr, nc))
    return dist[x][y] if dist[x][y] < INF else -1
